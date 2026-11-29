using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace mend_csharp_vul.cwe117
{
    [ApiController]
    [Route("api/[controller]")]
    public class LogController14 : ControllerBase
    {
        private readonly ILogger<LogController14> _logger;

        public LogController14(ILogger<LogController14> logger)
        {
            _logger = logger;
        }

        [HttpPost]
        public ActionResult<int> LogAndCalculate([FromBody] string input)
        {
            WriteLog(1, input);

            if (!int.TryParse(input, out int number))
            {
                _logger.LogError("Failed to parse input to integer.");
                return BadRequest("Input must be an integer.");
            }

            int result = number + 1;
            _logger.LogInformation($"Calculated result: {result}");

            return Ok(result);

            void WriteLog(int messageId, string s)
            {
                _logger.LogInformation($"Message {messageId}: Received input: {s}");
            }
        }
    }
}
