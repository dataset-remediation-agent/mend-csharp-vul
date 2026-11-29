using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe601
{
    [ApiController]
    [Route("api/[controller]")]
    public class RedirectController03 : ControllerBase
    {
        [HttpGet]
        public IActionResult RedirectToLocalUrl([FromQuery] string localPath)
        {
            if (string.IsNullOrEmpty(localPath))
            {
                return BadRequest("A local path is required.");
            }
            // Construct the absolute URL
            var absoluteUrl = new Uri(new Uri(Request.Scheme + "://" + Request.Host.Value), localPath).ToString();

            // Perform URL redirection
            return Redirect(absoluteUrl);
        }
    }
}
