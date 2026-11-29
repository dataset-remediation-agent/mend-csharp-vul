using Novell.Directory.Ldap;

namespace mend_csharp_vul.cwe90
{
    public class LdapSetup4
    {
        private readonly ILdapWrapper4 _ldapWrapper;

        public LdapSetup4(ILdapWrapper4 ldapWrapper)
        {
            _ldapWrapper = ldapWrapper;
        }

        public ILdapSearchResults Search(string baseDn, int scope, string filter, string[] attributes, bool typesOnly)
        {
            return _ldapWrapper.Search(baseDn, scope, filter, attributes, typesOnly);
        }
    }
}
