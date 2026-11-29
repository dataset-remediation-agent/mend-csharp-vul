using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Novell.Directory.Ldap;

namespace mend_csharp_vul.cwe90
{
    [ApiController]
    [Route("[controller]")]
    public class LdapController09 : ControllerBase
    {
        private readonly LdapSetup9 _ldapSetup;

        public LdapController09(LdapSetup9 ldapSetup)
        {
            _ldapSetup = ldapSetup;
        }

        private static string GetDc(HttpRequest request)
        {
            return request.Query["cd"].ToString() ?? string.Empty;
        }

        [HttpGet("LDAPController09")]
        public ActionResult<ILdapSearchResults> Search1(HttpRequest request)
        {
            string cd = GetDc(request);
            string username = request.Query["username"].ToString() ?? string.Empty;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(cd))
            {
                return BadRequest("Missing username or cd parameter");
            }

            string dn = $"OU=People,O={cd}";
            string filter = $"(username={username})";

            try
            {
                var results = _ldapSetup.Search(dn, LdapConnection.ScopeSub, filter, null, false);
                return Ok(results);
            }
            catch (LdapException e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"LDAP Error: {e.Message}");
            }
        }
    }
}
