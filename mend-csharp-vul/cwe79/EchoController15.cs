using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe79
{
    public class Profile
    {
        [Required,
         RegularExpression(@"^[ -~]+$", ErrorMessage = "Invalid Characters in First Name")]
        public string? FirstName { get; set; }

        [Required, RegularExpression(@"^[ -~]+$", ErrorMessage = "Invalid Characters in Last Name")]
        public string? LastName { get; set; }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class EchoController15 : ControllerBase
    {
        [HttpPost]
        public IActionResult Echo([FromBody] Profile profile)
        {
            if (ModelState.IsValid)
            {
                profile.FirstName = profile.FirstName?.TrimEnd();
                profile.LastName = profile.LastName?.TrimEnd();
                return Content(
                    $"First Name: {profile.FirstName}", "text/html");
            }
            else
            {
                return Content("Invalid Profile", "text/html");
            }
        }
    }
}
