using Microsoft.AspNetCore.Mvc;

namespace SwaggerMultiDocsDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet("public")]
        public IActionResult PublicEndpoint()
        {
            return Ok("This is visible in ALL swagger docs.");
        }

        [HttpGet("secure")]
        [ShowInLimitedSwagger]
        public IActionResult SecureEndpoint()
        {
            return Ok("This is only visible in LIMITED swagger doc (and ALL).");
        }
    }
}
