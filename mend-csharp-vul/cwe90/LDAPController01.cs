using Microsoft.AspNetCore.Mvc;
using Novell.Directory.Ldap;

namespace mend_csharp_vul.cwe90
{
    [ApiController]
    [Route("[controller]")]
    public class LdapController01 : ControllerBase
    {
        private readonly LdapSetup _ldapSetup;

        public LdapController01(LdapSetup ldapSetup)
        {
            _ldapSetup = ldapSetup;
        }

        [HttpGet("LDAPController01")]
        public IActionResult Search1([FromQuery] string cd, [FromQuery] string username)
        {
            try
            {
                string dn = $"OU=People,O={cd}";
                string filter = $"(username={username})";

                var results = _ldapSetup.Search(dn, LdapConnection.ScopeSub, filter, null, false);
                return Ok(results);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }
    }
}
