using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace mend_csharp_vul.cwe502
{
    [ApiController]
    [Route("[controller]")]
    public class DataController01 : ControllerBase
    {
        [HttpGet]
        public string Load([FromQuery] string data)
        {
            // Decode Base64-encoded JSON string
            byte[] decodedData = Convert.FromBase64String(data);
            string jsonData = Encoding.UTF8.GetString(decodedData);
            object deserializedObject = JsonConvert.DeserializeObject<object>(jsonData);
            return deserializedObject?.ToString() ?? string.Empty;
        }
    }
}
