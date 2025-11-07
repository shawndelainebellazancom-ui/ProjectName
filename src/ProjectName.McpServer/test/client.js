const { spawn } = require('child_process');

function prettyPrintJson(str) {
  // Try to parse JSON once. If that yields an object with a nested
  // `content[0].text` that itself is JSON-encoded, parse that too so
  // we present the actual tool output cleanly.
  try {
    const obj = JSON.parse(str);
    // If server wraps the real payload as an escaped JSON string
    if (obj && obj.content && Array.isArray(obj.content) && typeof obj.content[0].text === 'string') {
      try {
        const inner = JSON.parse(obj.content[0].text);
        return JSON.stringify(inner, null, 2);
      } catch (_) {
        // not JSON, fall through to pretty print outer object
      }
    }
    return JSON.stringify(obj, null, 2);
  } catch (e) {
    return str;
  }
}

function runTest() {
  const cwd = __dirname + '/..';
  const server = spawn('node', ['dist/index.js'], { cwd, stdio: ['pipe', 'pipe', 'pipe'] });

  let started = false;

  server.stdout.on('data', (data) => {
    const lines = data.toString().split(/\r?\n/).filter(Boolean);
    for (const line of lines) {
      // Try parse JSON response from MCP server
      console.log('[server stdout]', prettyPrintJson(line));
    }
  });

  server.stderr.on('data', (data) => {
    const text = data.toString();
    console.error('[server stderr]', text.trim());
    if (!started && text.includes('MCP Server started')) {
      started = true;
      // send request once when server is ready
      const req = {
        method: 'tools/call',
        params: {
          name: 'ollama_generate',
          arguments: {
            model: process.env.OLLAMA_MODEL || 'qwen2.5-coder:14b',
            prompt: 'Say hello from MCP test.'
          }
        }
      };
      console.log('[client] sending request:', JSON.stringify(req));
      server.stdin.write(JSON.stringify(req) + '\n');
    }
  });

  server.on('exit', (code, signal) => {
    console.log(`[server] exited code=${code} signal=${signal}`);
  });

  server.on('error', (err) => {
    console.error('[server error]', err);
  });

  // Safety timeout: stop after 60s to allow CLI/HTTP calls to complete
  setTimeout(() => {
    if (!server.killed) {
      console.log('Timeout reached — killing server.');
      server.kill();
    }
  }, 60000);
}

runTest();
