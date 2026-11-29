using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe79
{
    [ApiController]
    [Route("api/[controller]")]
    public class EchoController13 : ControllerBase
    {
        private static string HtmlContent(string message) => $"<html><body><h1>Message:</h1><p>{message}</p></body></html>";
        private IActionResult CreateContent(string message) => Content(HtmlContent(message), "text/html");
        [HttpGet]
        public IActionResult Echo([FromQuery] string message)
        {
            return CreateContent(message);
        }

    }
}
