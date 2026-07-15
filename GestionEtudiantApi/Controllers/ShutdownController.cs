using Microsoft.AspNetCore.Mvc;

namespace GestionEtudiant.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShutdownController : ControllerBase
    {
        private readonly IHostApplicationLifetime _applicationLifetime;

        public ShutdownController(IHostApplicationLifetime applicationLifetime)
        {
            _applicationLifetime = applicationLifetime;
        }

        [HttpPost]
        public IActionResult Post()
        {
            _applicationLifetime.StopApplication();
            return Ok(new { message = "L'API s'arrête..." });
        }
    }
}
