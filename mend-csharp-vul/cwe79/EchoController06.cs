using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe79
{
    [ApiController]
    [Route("api/[controller]")]
    public class EchoController06 : ControllerBase
    {
        [HttpGet]
        public IActionResult Echo([FromQuery] string message)
        {
            var htmlContent = HtmlContent(message);
            return Content(htmlContent, "text/html");

            string HtmlContent(string s)
            {
                string localHtmlContent = $"<html><body><h1>Message:</h1><p>{s}</p></body></html>";
                return localHtmlContent;
            }
        }
    }
}
