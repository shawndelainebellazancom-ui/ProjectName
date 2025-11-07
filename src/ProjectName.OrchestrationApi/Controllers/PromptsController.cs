using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectName.Application.Prompts;
using ProjectName.Domain.Entities;
using ProjectName.Domain.Interfaces;

namespace ProjectName.OrchestrationApi.Controllers
{
    /// <summary>
    /// PromptsController - Pure generic implementation
    /// Identical to PersonasController - no special logic
    /// All CRUD operations handled by BaseController
    /// </summary>
    [Route("api/[controller]")]
    public class PromptsController
        : BaseController<Prompt, PromptCreateDto, PromptReadDto, PromptUpdateDto>
    {
        public PromptsController(IGenericService<Prompt> service, IMapper mapper)
            : base(service, mapper)
        {
        }
    }
}
