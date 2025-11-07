import * as readline from 'readline';
import axios from 'axios';
import { exec as _exec } from 'child_process';
import { promisify } from 'util';
const exec = promisify(_exec);
import { config } from 'dotenv';

config();

const ORCHESTRATION_API_URL = process.env.PMCRO_API_URL || 'http://localhost:5100';
const OLLAMA_URL = process.env.OLLAMA_URL || 'http://localhost:11434';
const DEFAULT_OLLAMA_MODEL = process.env.OLLAMA_MODEL || 'qwen2.5:32b';

interface McpRequest {
    method: string;
    params?: {
        name?: string;
        arguments?: any;
    };
}

interface McpTool {
    name: string;
    description: string;
    inputSchema: object;
}

class McpServer {
    private tools: McpTool[] = [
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

    async handleRequest(requestJson: string): Promise<string> {
        try {
            const request: McpRequest = JSON.parse(requestJson);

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
        } catch (error) {
            return this.createErrorResponse(error instanceof Error ? error.message : 'Unknown error');
        }
    }

    private listTools(): string {
        return JSON.stringify({ tools: this.tools });
    }

    private async callTool(params: any): Promise<string> {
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
                if (!prompt) return this.createErrorResponse('Missing prompt');

                // Try HTTP Ollama API first
                try {
                    const resp = await axios.post(`${OLLAMA_URL}/api/generate`, {
                        model,
                        prompt
                    }, { timeout: 120000 });
                    return this.createToolResponse(resp.data);
                } catch (httpErr) {
                    // If HTTP fails, fallback to local ollama CLI if available
                    try {
                        const cmd = `ollama run ${model} "${prompt.replace(/"/g, '\\"')}"`;
                        const { stdout, stderr } = await exec(cmd, { timeout: 120000 });
                        if (stderr) {
                            // Some ollama runs may print to stderr; include it
                            return this.createToolResponse({ stdout: stdout.trim(), stderr: stderr.trim() });
                        }
                        return this.createToolResponse(stdout.trim());
                    } catch (cliErr: any) {
                        // Give clear combined error
                        const httpMsg = (httpErr as any)?.message || String(httpErr);
                        const cliMsg = cliErr?.message || String(cliErr);
                        return this.createErrorResponse(`HTTP error: ${httpMsg}; CLI error: ${cliMsg}`);
                    }
                }
            }

            // Fallback: call OrchestrationApi endpoint for other tools
            const response = await axios.post(
                `${ORCHESTRATION_API_URL}/api/${tool.name}`,
                params.arguments
            );

            return this.createToolResponse(response.data);
        } catch (err: any) {
            if (axios.isAxiosError(err)) {
                return this.createErrorResponse(err.response?.data?.message || err.message);
            }
            return this.createErrorResponse(err?.message ?? 'Error calling tool');
        }
    }

    private initialize(): string {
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

    private createToolResponse(content: any): string {
        return JSON.stringify({
            content: [{
                type: 'text',
                text: JSON.stringify(content)
            }]
        });
    }

    private createErrorResponse(message: string): string {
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
        } catch (error) {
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