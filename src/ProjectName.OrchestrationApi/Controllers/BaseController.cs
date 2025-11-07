using Microsoft.AspNetCore.Mvc;
using ProjectName.Domain.Interfaces;
using ProjectName.Application.Mappings;
using ProjectName.Domain.Entities;
using AutoMapper;

namespace ProjectName.OrchestrationApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BaseController<TEntity, TCreate, TRead, TUpdate> : ControllerBase
        where TEntity : EntityBase, new()
        where TCreate : ISource<TEntity>
        where TRead : IDestination<TEntity>, new()
        where TUpdate : ISource<TEntity>
    {
        private readonly IGenericService<TEntity> _service;
        private readonly IMapper _mapper;

        public BaseController(IGenericService<TEntity> service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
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

            return CreatedAtAction(nameof(Get), new { id = entity.Id }, readDto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TRead>> Update(Guid id, [FromBody] TUpdate updateDto, CancellationToken ct)
        {
            var existing = await _service.GetByIdAsync(id);
            if (existing == null) return NotFound();

            // Use the explicit UpdateDestination method\

            var dtoToEntity = _mapper.Map(updateDto, existing);

            await _service.UpdateAsync(existing);

            var readDto = new TRead();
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

        /// <summary>
        /// Apply property updates from DTO to existing entity.
        /// This method uses reflection to copy properties that exist on both types.
        /// Override this in derived controllers for custom update logic.
        /// </summary>
        protected virtual void ApplyUpdates(TEntity entity, TUpdate updateDto)
        {
            // Get all writable properties from the DTO
            var updateProperties = typeof(TUpdate).GetProperties()
                .Where(p => p.CanRead);

            foreach (var updateProp in updateProperties)
            {
                // Find matching property on entity
                var entityProp = typeof(TEntity).GetProperty(updateProp.Name);

                if (entityProp != null && entityProp.CanWrite)
                {
                    // Don't update these system properties
                    if (entityProp.Name == nameof(EntityBase.Id) ||
                        entityProp.Name == nameof(EntityBase.CreatedAt) ||
                        entityProp.Name == nameof(EntityBase.IsDeleted))
                    {
                        continue;
                    }

                    var value = updateProp.GetValue(updateDto);
                    entityProp.SetValue(entity, value);
                }
            }

            // Always update the timestamp
            entity.UpdatedAt = DateTime.UtcNow;
        }
    }
}