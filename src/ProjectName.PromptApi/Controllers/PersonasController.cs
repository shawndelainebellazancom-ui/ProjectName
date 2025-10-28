using Microsoft.AspNetCore.Mvc;
using ProjectName.Application.DTOs;
using ProjectName.Application.Mappings;
using ProjectName.Domain.Interfaces;

namespace ProjectName.PromptApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PersonasController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<PersonasController> _logger;

    public PersonasController(IUnitOfWork unitOfWork, ILogger<PersonasController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PersonaDto>>> GetAll(CancellationToken cancellationToken)
    {
        var personas = await _unitOfWork.Personas.GetAllAsync(cancellationToken);
        return Ok(personas.Select(p => p.ToDto()));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PersonaDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var persona = await _unitOfWork.Personas.GetByIdAsync(id, cancellationToken);

        if (persona == null)
            return NotFound();

        return Ok(persona.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<PersonaDto>> Create([FromBody] CreatePersonaDto dto, CancellationToken cancellationToken)
    {
        var persona = dto.ToEntity();
        await _unitOfWork.Personas.AddAsync(persona, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = persona.Id }, persona.ToDto());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var persona = await _unitOfWork.Personas.GetByIdAsync(id, cancellationToken);

        if (persona == null)
            return NotFound();

        _unitOfWork.Personas.Delete(persona);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}