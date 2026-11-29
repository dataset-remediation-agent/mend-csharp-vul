using Microsoft.AspNetCore.Mvc;
using Novell.Directory.Ldap;

namespace mend_csharp_vul.cwe90
{
    [ApiController]
    [Route("[controller]")]
    public class LdapController06 : ControllerBase
    {
        private readonly LdapSetup6 _ldapSetup;

        public LdapController06(LdapSetup6 ldapSetup)
        {
            _ldapSetup = ldapSetup;
        }

        [HttpGet("LDAPController06")]
        public ActionResult<ILdapSearchResults> Search1()
        {
            string cd = Request.Query["cd"].ToString() ?? string.Empty;
            string username = Request.Query["username"].ToString() ?? string.Empty;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(cd))
            {
                return BadRequest("Missing username or cd parameter");
            }

            string dn = $"OU=People,O={cd}";
            string filter = $"(username={username})";

            var results = _ldapSetup.Search(dn, LdapConnection.ScopeSub, filter, null, false);
            return Ok(results);
        }
    }
}
