using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace mend_csharp_vul.cwe117
{
    [ApiController]
    [Route("api/[controller]")]
    public class LogController01 : ControllerBase
    {
        private readonly ILogger<LogController01> _logger;

        public LogController01(ILogger<LogController01> logger)
        {
            _logger = logger;
        }

        [HttpPost]
        public ActionResult<int> LogAndCalculate([FromBody] string input)
        {
            _logger.LogInformation($"Received input: {input}");

            if (!int.TryParse(input, out int number))
            {
                _logger.LogError("Failed to parse input to integer.");
                return BadRequest("Input must be an integer.");
            }

            int result = number + 1;
            _logger.LogInformation($"Calculated result: {result}");

            return Ok(result);
        }
    }
}
