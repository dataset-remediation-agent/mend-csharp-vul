using System.Text;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe601
{
    [ApiController]
    [Route("api/[controller]")]
    public class RedirectController07 : ControllerBase
    {
        [HttpGet]
        public IActionResult RedirectToUrl([FromQuery] string localPath)
        {
            StringBuilder sb = new StringBuilder(localPath);
            sb.Append("?");
            sb.Append("param1=1");
            sb.Append("&");
            sb.Append("param2=2");
            sb.Append("&");
            sb.Append("param3=3");
            // Perform URL redirection
            return Redirect(sb.ToString());
        }
    }
}
