using System.Xml;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe643
{
    [ApiController]
    [Route("[controller]")]
    public class XPathController01 : ControllerBase
    {
        [HttpGet]
        public IActionResult Evaluate([FromQuery] string pass)
        {
            string xmlData = "<users><user pass='pass1'></user><user pass='pass2'></user></users>";

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(xmlData);

            string expression = $"/users/user[@pass='{pass}']";

            try
            {
                XmlNode resultNode = xmlDoc.SelectSingleNode(expression);
                return Ok(resultNode?.OuterXml ?? "No matching user found");
            }
            catch (Exception)
            {
                return BadRequest("Error: could not execute XPath statement.");
            }
        }
    }
}
