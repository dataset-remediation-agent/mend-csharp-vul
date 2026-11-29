using System.Text;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace mend_csharp_vul.cwe502
{
    [ApiController]
    [Route("[controller]")]
    public class DataController02 : ControllerBase
    {
        [HttpGet]
        public string Load([FromQuery] string data)
        {
            if (!string.IsNullOrEmpty(data))
            {
                byte[] decodedData = System.Convert.FromBase64String(data);
                string jsonData = Encoding.UTF8.GetString(decodedData);

                object deserializedObject = JsonConvert.DeserializeObject<object>(jsonData);
                return deserializedObject?.ToString() ?? string.Empty;
            }
            else
            {
                return "No valid data provided";
            }
        }
    }
}
