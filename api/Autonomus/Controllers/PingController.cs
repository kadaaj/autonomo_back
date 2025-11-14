using Microsoft.AspNetCore.Mvc;

namespace Autonomus.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PingController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { message = "API ok (sem acesso ao banco)" });
        }
    }
}
