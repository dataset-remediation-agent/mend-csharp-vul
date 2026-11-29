using System.Net;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe918
{
    [ApiController]
    [Route("[controller]")]
    public class RequestController09 : ControllerBase
    {
        public static string GetUrl(string url)
        {
            if (string.IsNullOrEmpty(url))
            {
                return "http://localhost";
            }
            return url;
        }

        public static WebResponse FetchUrl(string url)
        {
            WebRequest request = WebRequest.Create(url);
            return request.GetResponse();
        }

        [HttpGet]
        public string Fetch(string url)
        {
            string targetUrl = GetUrl(url);
            WebResponse response = FetchUrl(targetUrl);

            using (Stream dataStream = response.GetResponseStream())
            using (StreamReader reader = new StreamReader(dataStream))
            {
                string responseFromServer = reader.ReadToEnd();
                return responseFromServer;
            }
        }
    }
}
