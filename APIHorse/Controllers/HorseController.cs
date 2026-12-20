using Application.HorseApp.IHorseServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIHorse.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HorseController : ControllerBase
    {
        private readonly IHorseManager _manager;
        private readonly IHorseGetService _getService;

        public HorseController(IHorseManager manager, IHorseGetService getService )
        {
            _manager = manager;
            _getService = getService;
        }

        [Authorize]
        [HttpPost("generate-horse")]
        public async Task<IActionResult> GenerateHorseAsync(CancellationToken cancellationToken)
        {
            await _manager.HandleCreateHorseAsync(cancellationToken);

            return Ok();

        }

        [HttpGet("get-random-horses")]
        public async Task<IActionResult> GetRandomHorsesAsync()
        {
            var horses = await _getService.GetRandomHorsesAsync();

            return Ok(horses);
        }

    }
}
