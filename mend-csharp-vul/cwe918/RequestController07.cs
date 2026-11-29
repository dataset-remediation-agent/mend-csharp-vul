using System.Net;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe918
{
    [ApiController]
    [Route("[controller]")]
    public class RequestController07 : ControllerBase
    {
        public static Stream FetchUrl(string url)
        {
            WebRequest request = WebRequest.Create(url);
            WebResponse response = request.GetResponse();
            return response.GetResponseStream();
        }

        [HttpGet]
        public string Fetch(string url)
        {
            using (Stream dataStream = RequestController07.FetchUrl(url))
            using (StreamReader reader = new StreamReader(dataStream))
            {
                string responseFromServer = reader.ReadToEnd();
                return responseFromServer;
            }
        }
    }
}
