using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/tools")]
public class ToolsController : ControllerBase
{
 private readonly IEnumerable<ITool> _tools;
 public ToolsController(IEnumerable<ITool> tools) => _tools = tools;

 [HttpPost("execute/{toolName}")]
 public IActionResult Execute(string toolName, [FromBody] object? payload)
 {
 var tool = _tools.FirstOrDefault(t => t.Name.Equals(toolName, StringComparison.OrdinalIgnoreCase));
 if (tool is null) return NotFound();
 var res = tool.Execute(payload);
 return Ok(res);
 }
}
