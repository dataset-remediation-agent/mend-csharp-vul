using System.Xml;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe643
{
    [ApiController]
    [Route("[controller]")]
    public class XPathController10 : ControllerBase
    {
        [HttpGet]
        public IActionResult Evaluate([FromQuery] string password)
        {
            if (!string.IsNullOrEmpty(password))
            {
                try
                {
                    string xmlData = "<users><user pass='pass1'></user><user pass='pass2'></user></users>";
                    XmlDocument doc = new XmlDocument();
                    doc.LoadXml(xmlData);

                    string expression = $"/users/user[@pass='{password}']";
                    XmlNode node = doc.SelectSingleNode(expression);

                    bool isExist = node != null;
                    return Ok($"{{ \"data\": {isExist.ToString().ToLower()} }}");
                }
                catch (Exception e)
                {
                    return BadRequest($"{{ \"error\": \"An error occurred\", \"details\": \"{e.Message}\" }}");
                }
            }
            else
            {
                return BadRequest("{ \"error\": \"Password is required and cannot be empty\" }");
            }
        }
    }
}
