using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Novell.Directory.Ldap;

namespace mend_csharp_vul.cwe90
{
    [ApiController]
    [Route("[controller]")]
    public class LdapController04 : ControllerBase
    {
        private readonly LdapSetup4 _ldapSetup;

        public LdapController04(LdapSetup4 ldapSetup)
        {
            _ldapSetup = ldapSetup;
        }

        private ILdapSearchResults LdapSearch(string dn, string filter)
        {
            return _ldapSetup.Search(dn, LdapConnection.ScopeSub, filter, null, false);
        }

        [HttpGet("LDAPController04")]
        public ActionResult<ILdapSearchResults> Search1()
        {
            try
            {
                string cd = Request.Query["cd"].ToString() ?? string.Empty;
                string username = Request.Query["username"].ToString() ?? string.Empty;

                if (string.IsNullOrEmpty(username))
                {
                    return BadRequest("Username parameter is missing");
                }

                string dn = $"OU=People,O={cd}";
                string filter = $"(username={username})";

                var results = LdapSearch(dn, filter);
                return Ok(results);
            }
            catch (LdapException ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"LDAP Search Failed: {ex.Message}");
            }
        }
    }
}
