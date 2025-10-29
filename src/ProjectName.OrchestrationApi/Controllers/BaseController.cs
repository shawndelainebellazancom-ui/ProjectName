using Microsoft.AspNetCore.Mvc;
using ProjectName.Domain.Interfaces;
using ProjectName.Application.Mappings;
using ProjectName.Domain.Entities;

namespace ProjectName.OrchestrationApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GenericCrudController<TEntity, TCreate, TRead, TUpdate> : ControllerBase
        where TEntity : EntityBase, new()
        where TCreate : ISource<TEntity>
        where TRead : IDestination<TEntity>, new()
        where TUpdate : ISource<TEntity>
    {
        private readonly IGenericService<TEntity> _service;

        public GenericCrudController(IGenericService<TEntity> service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TRead>>> GetAll(CancellationToken ct)
        {
            var entities = await _service.GetAllAsync();
            var dtos = entities.Select(entity =>
            {
                var dto = new TRead();
                dto.FromSource(entity);
                return dto;
            });
            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TRead>> Get(Guid id, CancellationToken ct)
        {
            var entity = await _service.GetByIdAsync(id);
            if (entity == null) return NotFound();

            var dto = new TRead();
            dto.FromSource(entity);
            return Ok(dto);
        }

        [HttpPost]
        public async Task<ActionResult<TRead>> Create([FromBody] TCreate createDto, CancellationToken ct)
        {
            var entity = createDto.ToDestination();
            await _service.CreateAsync(entity);

            var readDto = new TRead();
            readDto.FromSource(entity);

            return CreatedAtAction(nameof(Get), new { id = (entity as dynamic).Id }, readDto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TRead>> Update(Guid id, [FromBody] TUpdate updateDto, CancellationToken ct)
        {
            var existing = await _service.GetByIdAsync(id);
            if (existing == null) return NotFound();

            var updated = updateDto.ToDestination();
            await _service.UpdateAsync(updated);

            var readDto = new TRead();
            readDto.FromSource(updated);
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
