using Microsoft.AspNetCore.Mvc;
using ProjectName.Application.AI.Tooling;
using System.Threading.Tasks;

namespace ProjectName.OrchestrationApi.Controllers
{
 [ApiController]
 [Route("api/ai/functions")]
 public class AgentFunctionsController : ControllerBase
 {
 private readonly FunctionRouter _router;

 public AgentFunctionsController(FunctionRouter router)
 {
 _router = router;
 }

 // POST api/ai/functions/{functionName}
 [HttpPost("{functionName}")]
 public async Task<IActionResult> InvokeFunction(string functionName)
 {
 using var sr = new System.IO.StreamReader(Request.Body);
 var body = await sr.ReadToEndAsync();

 var resultJson = await _router.ExecuteFunctionAsync(functionName, body, HttpContext.RequestAborted);

 // Assume resultJson is already serialized JSON string
 return Content(resultJson, "application/json");
 }
 }
}
