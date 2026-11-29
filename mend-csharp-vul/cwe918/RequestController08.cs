using System.Net;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe918
{
    [ApiController]
    [Route("[controller]")]
    public class RequestController08 : ControllerBase
    {
        public static string GetUrl(string url)
        {
            if (string.IsNullOrEmpty(url))
            {
                return "http://localhost";
            }
            return url;
        }

        [HttpGet]
        public string Fetch(string url)
        {
            string targetUrl = RequestController08.GetUrl(url);

            WebRequest request = WebRequest.Create(targetUrl);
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
