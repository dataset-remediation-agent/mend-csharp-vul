using System.Xml;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe643
{
    [ApiController]
    [Route("[controller]")]
    public class XPathController05 : ControllerBase
    {
        [HttpGet]
        public IActionResult Evaluate([FromQuery] string pass)
        {
            string xmlData = "<users><user pass='pass1'></user><user pass='pass2'></user></users>";
            try
            {

                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(xmlData);

                string expression = $"/users/user[@pass='{pass}']";

                XmlNode node = xmlDoc.SelectSingleNode(expression);
                bool isExist = node != null;

                return Ok(new { data = isExist });
            }
            catch (Exception e)
            {
                return BadRequest(new { error = "An error occurred", details = e.Message });
            }
        }
    }
}
