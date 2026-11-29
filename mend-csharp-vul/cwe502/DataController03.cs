using System.Text;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe502
{
    [ApiController]
    [Route("[controller]")]
    public class DataController03 : ControllerBase
    {
        [HttpGet]
        public string Load([FromQuery] string data)
{
    try
    {
        if (!string.IsNullOrEmpty(data))
        {
            byte[] decodedData = Convert.FromBase64String(data); 
            string jsonData = Encoding.UTF8.GetString(decodedData);

            object deserializedObject = JsonConvert.DeserializeObject<object>(jsonData);
            return deserializedObject?.ToString() ?? string.Empty;
        }
        else
        {
            return "No valid data provided";
        }
    }
    catch (FormatException)
    {
        return "No valid data provided"; 
    }
}

    }
}
