using APIEventos.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIEventos.Controllers
{
    [Route("api/[controller]")]
    public class ICAController : ControllerBase
    {
        private readonly ICAService _icaService;
        public ICAController(ICAService icaService)
        {
            _icaService = icaService;
        }

        [HttpPost("sync-events")]
        public async Task<IActionResult> SyncEvents()
        {

            return Ok(await _icaService.SyncICAEvents());
        }

    }
}
