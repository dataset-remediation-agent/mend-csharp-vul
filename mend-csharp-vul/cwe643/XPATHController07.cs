using System.Xml;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe643
{
    [ApiController]
    [Route("[controller]")]
    public class XPathController07 : ControllerBase
    {
        [HttpGet]
        public IActionResult Evaluate([FromQuery] string password)
        {
            if (password == null)
            {
                return BadRequest(new { error = "Password is missing" });
            }
            else if (password == string.Empty)
            {
                return BadRequest(new { error = "Password cannot be empty" });
            }
            else
            {
                string xmlData = "<users><user pass='pass1'></user><user pass='pass2'></user></users>";

                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(xmlData);

                string expression = $"/users/user[@pass='{password}']";

                XmlNode node = xmlDoc.SelectSingleNode(expression);
                bool isExist = node != null;

                return Ok(new { data = isExist });
            }
        }
    }
}
