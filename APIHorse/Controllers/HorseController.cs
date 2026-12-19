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

        public HorseController(IHorseManager manager)
        {
            _manager = manager;
        }

        [Authorize]
        [HttpPost("generate-horse")]
        public async Task<IActionResult> GenerateHorseAsync(CancellationToken cancellationToken)
        {
            await _manager.HandleCreateHorseAsync(cancellationToken);

            return Ok();

        }

    }
}
