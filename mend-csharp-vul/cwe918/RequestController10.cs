using System.Net;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe918
{
    [ApiController]
    [Route("[controller]")]
    public class RequestController10 : ControllerBase
    {
        [HttpGet]
        public IActionResult Fetch(string url)
        {
            string targetUrl = url;

            if (!string.IsNullOrEmpty(targetUrl))
            {
                string response;

                try
                {
                    using (WebResponse webResponse = WebRequest.Create(targetUrl).GetResponse())
                    using (Stream dataStream = webResponse.GetResponseStream())
                    using (StreamReader reader = new StreamReader(dataStream))
                    {
                        response = reader.ReadToEnd();
                    }

                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return StatusCode(500, $"Error: {ex.Message}");
                }
            }

            return BadRequest("No URL provided");
        }
    }
}
