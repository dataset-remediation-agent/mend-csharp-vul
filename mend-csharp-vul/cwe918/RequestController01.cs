using System.Net;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe918
{
    [ApiController]
    [Route("api/[controller]")]
    public class RequestController01 : ControllerBase
    {
        [HttpGet]
        public string Fetch(string url)
        {
            WebRequest request = WebRequest.Create(url);
            WebResponse response = request.GetResponse();
            
            using (Stream dataStream = response.GetResponseStream())
            using (StreamReader reader = new StreamReader(dataStream))
            {
                string responseFromServer = reader.ReadToEnd();
                return responseFromServer;
            }
        }
    }
}
