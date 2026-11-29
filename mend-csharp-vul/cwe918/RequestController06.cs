using System.Net;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe918
{
    [ApiController]
    [Route("[controller]")]
    public class RequestController06 : ControllerBase
    {
        [HttpGet]
        public IActionResult Fetch(string url)
        {
            if (!string.IsNullOrEmpty(url))
            {
                try
                {
                    WebRequest request = WebRequest.Create(url);
                    WebResponse response = request.GetResponse();

                    using (Stream dataStream = response.GetResponseStream())
                    using (StreamReader reader = new StreamReader(dataStream))
                    {
                        string responseFromServer = reader.ReadToEnd();
                        return Ok(responseFromServer);
                    }
                }
                catch (Exception e)
                {
                    return StatusCode(500, new { error = "Request failed", details = e.Message });
                }
            }
            else
            {
                return BadRequest(new { error = "No URL provided" });
            }
        }
    }
}
