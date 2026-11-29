using Microsoft.AspNetCore.Mvc;
using Novell.Directory.Ldap;

namespace mend_csharp_vul.cwe90
{
    [ApiController]
    [Route("[controller]")]
    public class LdapController03 : ControllerBase
    {
        private readonly LdapSetup3 _ldapSetup;

        public LdapController03(LdapSetup3 ldapSetup)
        {
            _ldapSetup = ldapSetup;
        }

        [HttpGet("LDAPController03")]
        public ActionResult<ILdapSearchResults> Search1()
        {
            string cd = Request.Query["cd"].ToString() ?? string.Empty;
            string username = Request.Query["username"].ToString() ?? string.Empty;

            if (string.IsNullOrEmpty(username))
            {
                return BadRequest("Username parameter is missing");
            }

            string dn = $"OU=People,O={cd}";
            string filter = $"(username={username})";

            try
            {
                var results = _ldapSetup.Search(dn, LdapConnection.ScopeSub, filter, null, false);
                return Ok(results);
            }
            catch (LdapException)
            {
                return StatusCode(500, "LDAP Search Failed");
            }
        }
    }
}
