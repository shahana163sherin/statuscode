using Microsoft.AspNetCore.Mvc;

namespace statuscode.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet("error500")]
        public IActionResult Get()
        {
            try
            {
                string str = null;
                int len = str.Length;
                return Ok();
            }
            catch
            {
                return StatusCode(500, "Internal server error");
            }

        }
        [HttpGet("not implemented")]
        public IActionResult error501()
        {
            return StatusCode(501, "Not Implemented");
        }
        [HttpGet("Bad Gateway")]
        public IActionResult BadGateway()
        {
            return StatusCode(502, "Bad Gateway");
        }
        [HttpGet("Service UnAvailable")]
    public IActionResult error503()
        {
            return StatusCode(503, "Service UnAvailable");
        }
        [HttpGet("GateWay Timeout")]
        public IActionResult GateWay()
        {
            return StatusCode(504, "GateWay Timeout");
        }
    }
}
