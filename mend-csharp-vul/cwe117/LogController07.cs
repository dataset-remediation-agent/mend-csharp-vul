using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace mend_csharp_vul.cwe117
{
    [ApiController]
    [Route("api/[controller]")]
    public class LogController07 : ControllerBase
    {
        private readonly ILogger<LogController07> _logger;

        public LogController07(ILogger<LogController07> logger)
        {
            _logger = logger;
        }

        [HttpPost]
        public ActionResult<int> LogAndCalculate([FromBody] string[] input)
        {
            foreach (string singleInput in input)
            {
                _logger.LogInformation($"Received input: {singleInput}");

                if (!int.TryParse(singleInput, out int number))
                {
                    _logger.LogError("Failed to parse input to integer.");
                    return BadRequest("Input must be an integer.");
                }

                int result = number + 1;
                _logger.LogInformation($"Calculated result: {result}");
            }
            return Ok(0);
        }
    }
}
