using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe79
{
    [ApiController]
    [Route("api/[controller]")]
    public class EchoController01 : ControllerBase
    {
        [HttpGet]
        public IActionResult Echo([FromQuery] string message)
        {
            return Content($"You said: {message}");
        }
    }
}
