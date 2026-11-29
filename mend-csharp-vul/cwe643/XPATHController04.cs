using System.Xml;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe643
{
    [ApiController]
    [Route("[controller]")]
    public class XPathController04 : ControllerBase
    {
        public string GetPassword(string pass)
        {
            return pass;
        }

        [HttpGet]
        public IActionResult Evaluate([FromQuery] string pass)
        {
            string password = GetPassword(pass);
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
