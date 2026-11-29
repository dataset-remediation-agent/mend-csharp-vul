using System.Xml;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe643
{
    [ApiController]
    [Route("[controller]")]
    public class XPathController09 : ControllerBase
    {
        [HttpGet]
        public IActionResult Evaluate([FromQuery] string password)
        {
            try
            {
                if (!string.IsNullOrEmpty(password))
                {
                    string xmlData = "<users><user pass='pass1'></user><user pass='pass2'></user></users>";
                    XmlDocument doc = new XmlDocument();
                    doc.LoadXml(xmlData);

                    string expression = $"/users/user[@pass='{password}']";
                    XmlNode node = doc.SelectSingleNode(expression);

                    bool isExist = node != null;
                    return Ok($"{{ \"data\": {isExist.ToString().ToLower()} }}");
                }
                else
                {
                    return BadRequest("{ \"error\": \"Password not provided\" }");
                }
            }
            catch (Exception e)
            {
                return BadRequest($"{{ \"error\": \"An error occurred\", \"details\": \"{e.Message}\" }}");
            }
        }
    }
}
