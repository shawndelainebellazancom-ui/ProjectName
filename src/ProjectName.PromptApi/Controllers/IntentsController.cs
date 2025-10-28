using Microsoft.AspNetCore.Mvc;
using ProjectName.Application.DTOs;
using ProjectName.Application.Mappings;
using ProjectName.Domain.Interfaces;

namespace ProjectName.PromptApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IntentsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public IntentsController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<IntentDto>>> GetAll(CancellationToken cancellationToken)
    {
        var intents = await _unitOfWork.Intents.GetAllAsync(cancellationToken);
        return Ok(intents.Select(i => i.ToDto()));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<IntentDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var intent = await _unitOfWork.Intents.GetByIdAsync(id, cancellationToken);

        if (intent == null)
            return NotFound();

        return Ok(intent.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<IntentDto>> Create([FromBody] CreateIntentDto dto, CancellationToken cancellationToken)
    {
        var intent = dto.ToEntity();
        await _unitOfWork.Intents.AddAsync(intent, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = intent.Id }, intent.ToDto());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var intent = await _unitOfWork.Intents.GetByIdAsync(id, cancellationToken);

        if (intent == null)
            return NotFound();

        _unitOfWork.Intents.Delete(intent);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}