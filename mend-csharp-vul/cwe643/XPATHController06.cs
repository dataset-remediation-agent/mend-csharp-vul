using System.Xml;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe643
{
    [ApiController]
    [Route("[controller]")]
    public class XPathController06 : ControllerBase
    {
        public bool ExecuteXPath(string password)
        {
            string xmlData = "<users><user pass='pass1'></user><user pass='pass2'></user></users>";

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(xmlData);

            string expression = $"/users/user[@pass='{password}']";
            XmlNode node = xmlDoc.SelectSingleNode(expression);
            return node != null;
        }

        [HttpGet]
        public IActionResult Evaluate([FromQuery] string password)
        {
            bool result = ExecuteXPath(password);

            return Ok(new { data = result });
        }
    }
}
