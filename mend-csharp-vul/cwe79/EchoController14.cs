using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe79
{
    [ApiController]
    [Route("api/[controller]")]
    public class EchoController14 : ControllerBase
    {
        private const string ServeMode = "default"; // Example value, adjust based on your application logic
        [HttpGet]
        public IActionResult Echo([FromQuery] string path, string? folder = null)
        {
            // Generate the HTML content
            string htmlContent = GenerateInfo(path);

            return Content(htmlContent, "text/html");
        }
        
        private string GenerateInfo(string filePath)
        {
            filePath = $"/{filePath.Substring(0, filePath.LastIndexOf('.'))}.html";
            string mode = ServeMode; // Use the application's serving mode here

            return $@"
                <h2>Please note that .min/.max is no longer supported</h2>
                <h3>Current serving mode is {mode}</h3>
                <h3>Please go to <a href='{filePath}'>Unversioned Link</a> to view the page</h3>
                <h3></h3>
                <h3><a href='/serve_mode=default'>Change to DEFAULT mode (unminified JS)</a></h3>
                <h3><a href='/serve_mode=minified'>Change to COMPILED mode (minified JS)</a></h3>
                <h3><a href='/serve_mode=cdn'>Change to CDN mode (prod JS)</a></h3>";
        }
    }
}
