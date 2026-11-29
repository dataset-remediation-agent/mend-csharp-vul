using System.Text;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe502
{
    [ApiController]
    [Route("[controller]")]
    public class DataController04 : ControllerBase
    {
        [HttpGet]
        public string Load([FromQuery] string data)
        {
            try
            {
                byte[] decodedData = Convert.FromBase64String(data);
                string jsonData = Encoding.UTF8.GetString(decodedData);

                object deserializedObject = JsonConvert.DeserializeObject<object>(jsonData);
                return deserializedObject?.ToString() ?? string.Empty;
            }
            catch (Exception e)
            {
                return "Error: " + e.Message;
            }
        }
    }
}
