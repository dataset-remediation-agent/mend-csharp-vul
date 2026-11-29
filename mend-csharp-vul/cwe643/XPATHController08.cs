using System.Xml;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe643
{
    [ApiController]
    [Route("[controller]")]
    public class XPathController08 : ControllerBase
    {
        private string GetExpression(string password)
        {
            return $"/users/user[@pass='{password}']";
        }

        [HttpGet]
        public IActionResult Evaluate([FromQuery] string password)
        {
            string expression = GetExpression(password);

            string xmlData = "<users><user pass='pass1'></user><user pass='pass2'></user></users>";

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(xmlData);

            XmlNode node = xmlDoc.SelectSingleNode(expression);
            bool isExist = node != null;

            return Ok(new { data = isExist });
        }
    }
}
