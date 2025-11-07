using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ProjectName.Application.Intents;
using ProjectName.Domain.Entities;
using ProjectName.Domain.Interfaces;

namespace ProjectName.OrchestrationApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IntentsController : ControllerBase
    {
        private readonly IGenericService<Intent> _service;
        private readonly IMapper _mapper;

        public IntentsController(IGenericService<Intent> service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<IntentReadDto>>> GetAll(CancellationToken ct)
        {
            var entities = await _service.GetAllAsync();
            var dtos = entities.Select(e =>
            {
                var dto = new IntentReadDto();
                dto.FromSource(e);
                return dto;
            });
            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<IntentReadDto>> Get(Guid id, CancellationToken ct)
        {
            var entity = await _service.GetByIdAsync(id);
            if (entity == null) return NotFound();

            var dto = new IntentReadDto();
            dto.FromSource(entity);
            return Ok(dto);
        }

        [HttpPost]
        public async Task<ActionResult<IntentReadDto>> Create([FromBody] IntentCreateDto createDto, CancellationToken ct)
        {
            var entity = createDto.ToDestination();
            await _service.CreateAsync(entity);

            var readDto = new IntentReadDto();
            readDto.FromSource(entity);

            return CreatedAtAction(nameof(Get), new { id = entity.Id }, readDto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<IntentReadDto>> Update(Guid id, [FromBody] IntentUpdateDto updateDto, CancellationToken ct)
        {
            var existing = await _service.GetByIdAsync(id);
            if (existing == null) return NotFound();

            _mapper.Map(updateDto, existing);
            await _service.UpdateAsync(existing);

            var readDto = new IntentReadDto();
            readDto.FromSource(existing);
            return Ok(readDto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            var entity = await _service.GetByIdAsync(id);
            if (entity == null) return NotFound();

            await _service.DeleteAsync(entity.Id);

            return NoContent();
        }
    }
}
