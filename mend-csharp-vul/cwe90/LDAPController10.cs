using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Novell.Directory.Ldap;

namespace mend_csharp_vul.cwe90
{
    [ApiController]
    [Route("[controller]")]
    public class LdapController10 : ControllerBase
    {
        private readonly LdapSetup10 _ldapSetup;

        public LdapController10(LdapSetup10 ldapSetup)
        {
            _ldapSetup = ldapSetup;
        }

        [HttpGet("LDAPController10")]
        public ActionResult<ILdapSearchResults> Search1(HttpRequest request)
        {
            string cd = request.Query["cd"].ToString() ?? string.Empty;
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
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error: {e.Message}");
            }
        }
    }
}
