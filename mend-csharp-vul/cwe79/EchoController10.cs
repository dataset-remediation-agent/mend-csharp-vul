using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe79
{
    [ApiController]
    [Route("api/[controller]")]
    public class EchoController10 : ControllerBase
    {
        [HttpGet]
        public IActionResult Echo([FromQuery] string url)
        {
            var htmlContent = HtmlContent(url);

            return Content(htmlContent, "text/html");
        }

        private static string HtmlContent(string url)
        {
            // Extract the URL after "/iframe/" from the request path
            string iframeSrc = url.Substring(7);

            // Construct the HTML content with the iframe
            string htmlContent = $@"<!doctype html>
                <html style=""width:100%; height:100%;"">
                    <body style=""width:98%; height:98%;"">
                        <iframe src=""{iframeSrc}""
                            style=""width:100%; height:100%;"">
                        </iframe>
                    </body>
                </html>";
            return htmlContent;
        }
    }
}
