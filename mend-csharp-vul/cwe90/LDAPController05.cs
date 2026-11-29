using Microsoft.AspNetCore.Mvc;
using Novell.Directory.Ldap;

namespace mend_csharp_vul.cwe90
{
    [ApiController]
    [Route("[controller]")]
    public class LdapController05 : ControllerBase
    {
        private readonly LdapSetup5 _ldapSetup;

        public LdapController05(LdapSetup5 ldapSetup)
        {
            _ldapSetup = ldapSetup;
        }

        private ILdapSearchResults LdapSearch(string dn, string filter)
        {
            try
            {
                return _ldapSetup.Search(dn, LdapConnection.ScopeSub, filter, null, false);
            }
            catch (LdapException)
            {
                return null;
            }
        }

        [HttpGet("LDAPController05")]
        public ActionResult<object> Search1()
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
    }
}
