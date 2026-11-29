using System.Text;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe502
{
    [ApiController]
    [Route("[controller]")]
    public class DataController09 : ControllerBase
    {
        [HttpGet]
        public string Load([FromQuery] string data)
        {
            string deserializedData = DeserializeInput(data);
            return deserializedData;
        }

        private string DeserializeInput(string data)
        {
            try
            {
                byte[] decodedData = System.Convert.FromBase64String(data);
                string jsonData = Encoding.UTF8.GetString(decodedData);

                object deserializedObject = JsonConvert.DeserializeObject<object>(jsonData);
                return deserializedObject?.ToString() ?? string.Empty;
            }
            catch (System.Exception)
            {
                return "Deserialization failed";
            }
        }
    }
}
