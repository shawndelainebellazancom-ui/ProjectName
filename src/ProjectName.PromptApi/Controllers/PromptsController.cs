using Microsoft.AspNetCore.Mvc;
using ProjectName.Application.DTOs;
using ProjectName.Application.Mappings;
using ProjectName.Domain.Interfaces;

namespace ProjectName.PromptApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PromptsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<PromptsController> _logger;

    public PromptsController(IUnitOfWork unitOfWork, ILogger<PromptsController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    /// <summary>
    /// Get all prompts
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PromptDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PromptDto>>> GetAll(CancellationToken cancellationToken)
    {
        var prompts = await _unitOfWork.Prompts.GetAllAsync(cancellationToken);
        return Ok(prompts.Select(p => p.ToDto()));
    }

    /// <summary>
    /// Get prompt by ID
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PromptDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PromptDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var prompt = await _unitOfWork.Prompts.GetByIdAsync(id, cancellationToken);

        if (prompt == null)
            return NotFound(new { message = $"Prompt with ID {id} not found" });

        return Ok(prompt.ToDto());
    }

    /// <summary>
    /// Create new prompt
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(PromptDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PromptDto>> Create([FromBody] CreatePromptDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var prompt = dto.ToEntity();
            await _unitOfWork.Prompts.AddAsync(prompt, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = prompt.Id }, prompt.ToDto());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating prompt");
            return BadRequest(new { message = "Failed to create prompt", error = ex.Message });
        }
    }

    /// <summary>
    /// Update existing prompt
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePromptDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var prompt = await _unitOfWork.Prompts.GetByIdAsync(id, cancellationToken);

            if (prompt == null)
                return NotFound(new { message = $"Prompt with ID {id} not found" });

            prompt.Name = dto.Name;
            prompt.Version = dto.Version;
            prompt.State = dto.State;

            _unitOfWork.Prompts.Update(prompt);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating prompt {Id}", id);
            return BadRequest(new { message = "Failed to update prompt", error = ex.Message });
        }
    }

    /// <summary>
    /// Delete prompt (soft delete)
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var prompt = await _unitOfWork.Prompts.GetByIdAsync(id, cancellationToken);

        if (prompt == null)
            return NotFound(new { message = $"Prompt with ID {id} not found" });

        _unitOfWork.Prompts.Delete(prompt);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}