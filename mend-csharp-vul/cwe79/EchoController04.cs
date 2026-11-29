using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe79
{
    [ApiController]
    [Route("api/[controller]")]
    public class EchoController04 : ControllerBase
    {
        [HttpGet]
        public IActionResult Echo([FromQuery] string message)
        {
            var htmlContent = BuildHtmlContent(message);
            return new ContentResult
            {
                ContentType = "text/html",
                StatusCode = 200,
                Content = htmlContent
            };
        }

        private static string BuildHtmlContent(string message)
        {
            string htmlContent = $"<html><body><h1>Message:</h1><p>{message}</p></body></html>";
            return htmlContent;
        }
    }
}
