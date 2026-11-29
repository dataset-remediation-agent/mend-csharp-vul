using System.Text;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe502
{
    [ApiController]
    [Route("[controller]")]
    public class DataController10 : ControllerBase
    {
        [HttpGet]
        public string Load([FromQuery] string data)
        {
            string userInput = InputHandler.GetUserInput(data);
            
            byte[] decodedData = System.Convert.FromBase64String(userInput);
            string jsonData = Encoding.UTF8.GetString(decodedData);

            object deserializedObject = JsonConvert.DeserializeObject<object>(jsonData);
            return deserializedObject?.ToString() ?? string.Empty;
        }
    }
}
