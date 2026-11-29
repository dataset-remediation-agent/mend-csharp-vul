using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe78
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommandController06 : ControllerBase
    {
        [HttpPost("execute")]
        public IActionResult Execute([FromQuery] string action)
        {
            CommandExecutor.Execute(action); 
            return Ok("{\"message\":\"Command executed\"}");
        }
    }
}
