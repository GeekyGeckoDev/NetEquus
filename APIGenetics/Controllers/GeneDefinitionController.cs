using Application.GeneticsApp.GeneManagers;
using Application.GeneticsApp.IGeneServices;
using Microsoft.AspNetCore.Mvc;
using Shared.Dtos.GeneticDtos;

namespace APIGenetics.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GeneDefinitionController : ControllerBase
    {
        private readonly IGeneDefinitionManager _definitionManager;

        public GeneDefinitionController(IGeneDefinitionManager definitionManager)
        {
            _definitionManager = definitionManager;
        }

        [HttpPost("create-genedefinition")]
        public async Task<IActionResult> CreateBreedDefinition([FromBody] GeneDefinitionCreateDto dto, CancellationToken cancellationToken)
        {
            await _definitionManager.HandleGeneDefinitionCreateAsync(dto, cancellationToken);

            return Ok();
        }

    }
}
