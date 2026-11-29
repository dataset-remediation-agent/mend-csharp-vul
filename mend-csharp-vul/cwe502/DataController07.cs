using System.Text;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe502
{
    [ApiController]
    [Route("[controller]")]
    public class DataController07 : ControllerBase
    {
        [HttpGet]
        public string Load([FromQuery] string data)
        {
            if (!string.IsNullOrEmpty(data))
            {
                try
                {
                    byte[] decodedData = System.Convert.FromBase64String(data);
                    string jsonData = Encoding.UTF8.GetString(decodedData);

                    object deserializedObject = JsonConvert.DeserializeObject<object>(jsonData);
                    return deserializedObject?.ToString() ?? string.Empty;
                }
                catch (System.Exception e)
                {
                    return "Error during deserialization: " + e.Message;
                }
            }
            else
            {
                return "No valid data provided";
            }
        }
    }
}
