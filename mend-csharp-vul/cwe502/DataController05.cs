using System.Text;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe502
{
    [ApiController]
    [Route("[controller]")]
    public class DataController05 : ControllerBase
    {
        [HttpGet]
        public string Load([FromQuery] string data)
        {
            object user = DeserializeInput(data);
            return user?.ToString() ?? String.Empty;
        }

        private object DeserializeInput(string data)
        {
            byte[] decodedData = System.Convert.FromBase64String(data);
            string jsonData = Encoding.UTF8.GetString(decodedData);

            object deserializedObject = JsonConvert.DeserializeObject<object>(jsonData);
            return deserializedObject;
        }
    }
}
