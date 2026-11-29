using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe79
{
    [ApiController]
    [Route("api/[controller]")]
    public class EchoController07 : ControllerBase
    {
        [HttpGet]
        public IActionResult Echo(
            [FromQuery] string body)
        {
            var frameHtml = "dist.3p/current/frame.max.html";

            string experimentsBlock = string.Empty;
            if (!string.IsNullOrEmpty(body) && body.Contains("experiments"))
            {
                var experiments = body.Split('=')[1];
                var stringArray = $"\"{string.Join("\",\"", experiments.Split(','))}\"";
                experimentsBlock = $@"
                    <script>
                        window.AMP_CONFIG = window.AMP_CONFIG ;
                window.AMP_CONFIG['allow-doc-opt-in'] = (window.AMP_CONFIG['allow-doc-opt-in'] || []).concat([{stringArray}]);
                    </script>
                    <meta name='amp-experiments-opt-in' content='{experiments}'>";
            }
            var head = $"{experimentsBlock}" +
                       $"<meta name=\"amp-3p-iframe-src\" content=\"http://localhost:9876/{frameHtml}\">";

            var doc = ComposeDocument(body, head);
            
            return Content(doc, "text/html");
        }
        
        private string ComposeDocument(string body, string head)
        {
            return $"<html><head>{head}</head><body>{body}</body></html>";
        }
    }
}
