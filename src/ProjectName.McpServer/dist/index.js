"use strict";
var __createBinding = (this && this.__createBinding) || (Object.create ? (function(o, m, k, k2) {
    if (k2 === undefined) k2 = k;
    var desc = Object.getOwnPropertyDescriptor(m, k);
    if (!desc || ("get" in desc ? !m.__esModule : desc.writable || desc.configurable)) {
      desc = { enumerable: true, get: function() { return m[k]; } };
    }
    Object.defineProperty(o, k2, desc);
}) : (function(o, m, k, k2) {
    if (k2 === undefined) k2 = k;
    o[k2] = m[k];
}));
var __setModuleDefault = (this && this.__setModuleDefault) || (Object.create ? (function(o, v) {
    Object.defineProperty(o, "default", { enumerable: true, value: v });
}) : function(o, v) {
    o["default"] = v;
});
var __importStar = (this && this.__importStar) || (function () {
    var ownKeys = function(o) {
        ownKeys = Object.getOwnPropertyNames || function (o) {
            var ar = [];
            for (var k in o) if (Object.prototype.hasOwnProperty.call(o, k)) ar[ar.length] = k;
            return ar;
        };
        return ownKeys(o);
    };
    return function (mod) {
        if (mod && mod.__esModule) return mod;
        var result = {};
        if (mod != null) for (var k = ownKeys(mod), i = 0; i < k.length; i++) if (k[i] !== "default") __createBinding(result, mod, k[i]);
        __setModuleDefault(result, mod);
        return result;
    };
})();
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
const readline = __importStar(require("readline"));
const axios_1 = __importDefault(require("axios"));
const child_process_1 = require("child_process");
const util_1 = require("util");
const exec = (0, util_1.promisify)(child_process_1.exec);
const dotenv_1 = require("dotenv");
(0, dotenv_1.config)();
const ORCHESTRATION_API_URL = process.env.PMCRO_API_URL || 'http://localhost:5100';
const OLLAMA_URL = process.env.OLLAMA_URL || 'http://localhost:11434';
const DEFAULT_OLLAMA_MODEL = process.env.OLLAMA_MODEL || 'qwen2.5:32b';
class McpServer {
    tools = [
        {
            name: "execute_workflow",
            description: "Starts a new cognitive cycle with the given intent",
            inputSchema: {
                type: "object",
                properties: {
                    intentId: {
                        type: "string",
                        description: "The ID of the intent to process"
                    }
                },
                required: ["intentId"]
            }
        },
        {
            name: "query_trail",
            description: "Queries the current state of a cognitive cycle",
            inputSchema: {
                type: "object",
                properties: {
                    cycleId: {
                        type: "string",
                        description: "The ID of the cycle to query"
                    }
                },
                required: ["cycleId"]
            }
        },
        {
            name: "generate_prompt",
            description: "Generates a prompt from a template and context",
            inputSchema: {
                type: "object",
                properties: {
                    template: {
                        type: "string",
                        description: "The prompt template"
                    },
                    context: {
                        type: "object",
                        description: "Context variables for template interpolation"
                    }
                },
                required: ["template"]
            }
        },
        {
            name: "ollama_generate",
            description: "Generate text via local Ollama (direct call)",
            inputSchema: {
                type: "object",
                properties: {
                    model: { type: "string", description: "Ollama model name" },
                    prompt: { type: "string", description: "Prompt text" }
                },
                required: ["prompt"]
            }
        }
    ];
    async handleRequest(requestJson) {
        try {
            const request = JSON.parse(requestJson);
            switch (request.method) {
                case 'tools/list':
                    return this.listTools();
                case 'tools/call':
                    return await this.callTool(request.params);
                case 'initialize':
                    return this.initialize();
                default:
                    return this.createErrorResponse(`Unknown method: ${request.method}`);
            }
        }
        catch (error) {
            return this.createErrorResponse(error instanceof Error ? error.message : 'Unknown error');
        }
    }
    listTools() {
        return JSON.stringify({ tools: this.tools });
    }
    async callTool(params) {
        if (!params?.name) {
            return this.createErrorResponse('Missing tool name');
        }
        const tool = this.tools.find(t => t.name === params.name);
        if (!tool) {
            return this.createErrorResponse(`Unknown tool: ${params.name}`);
        }
        try {
            // If this is the Ollama generator, call Ollama directly
            if (tool.name === 'ollama_generate') {
                const model = params.arguments?.model || DEFAULT_OLLAMA_MODEL;
                const prompt = params.arguments?.prompt;
                if (!prompt)
                    return this.createErrorResponse('Missing prompt');
                // Try HTTP Ollama API first
                try {
                    const resp = await axios_1.default.post(`${OLLAMA_URL}/api/generate`, {
                        model,
                        prompt
                    }, { timeout: 120000 });
                    return this.createToolResponse(resp.data);
                }
                catch (httpErr) {
                    // If HTTP fails, fallback to local ollama CLI if available
                    try {
                        const cmd = `ollama run ${model} "${prompt.replace(/"/g, '\\"')}"`;
                        const { stdout, stderr } = await exec(cmd, { timeout: 120000 });
                        if (stderr) {
                            // Some ollama runs may print to stderr; include it
                            return this.createToolResponse({ stdout: stdout.trim(), stderr: stderr.trim() });
                        }
                        return this.createToolResponse(stdout.trim());
                    }
                    catch (cliErr) {
                        // Give clear combined error
                        const httpMsg = httpErr?.message || String(httpErr);
                        const cliMsg = cliErr?.message || String(cliErr);
                        return this.createErrorResponse(`HTTP error: ${httpMsg}; CLI error: ${cliMsg}`);
                    }
                }
            }
            // Fallback: call OrchestrationApi endpoint for other tools
            const response = await axios_1.default.post(`${ORCHESTRATION_API_URL}/api/${tool.name}`, params.arguments);
            return this.createToolResponse(response.data);
        }
        catch (err) {
            if (axios_1.default.isAxiosError(err)) {
                return this.createErrorResponse(err.response?.data?.message || err.message);
            }
            return this.createErrorResponse(err?.message ?? 'Error calling tool');
        }
    }
    initialize() {
        return JSON.stringify({
            protocolVersion: '2024-11-05',
            serverInfo: {
                name: 'projectname-mcp-server',
                version: '1.0.0'
            },
            capabilities: {
                tools: {}
            }
        });
    }
    createToolResponse(content) {
        return JSON.stringify({
            content: [{
                    type: 'text',
                    text: JSON.stringify(content)
                }]
        });
    }
    createErrorResponse(message) {
        return JSON.stringify({
            error: {
                code: -32000,
                message
            }
        });
    }
}
async function main() {
    const server = new McpServer();
    const rl = readline.createInterface({
        input: process.stdin,
        output: process.stdout,
        terminal: false
    });
    console.error('MCP Server started. Reading from stdin...');
    rl.on('line', async (line) => {
        try {
            const response = await server.handleRequest(line);
            console.log(response);
        }
        catch (error) {
            console.error('Error processing request:', error);
            const errorResponse = JSON.stringify({
                error: {
                    code: -32000,
                    message: error instanceof Error ? error.message : 'Unknown error'
                }
            });
            console.log(errorResponse);
        }
    });
}
main().catch(console.error);
