using Novell.Directory.Ldap;

namespace mend_csharp_vul.cwe90
{
    public class LdapSetup5
    {
        private readonly ILdapWrapper5 _ldapWrapper;

        public LdapSetup5(ILdapWrapper5 ldapWrapper)
        {
            _ldapWrapper = ldapWrapper;
        }

        public ILdapSearchResults Search(string baseDn, int scope, string filter, string[] attributes, bool typesOnly)
        {
            return _ldapWrapper.Search(baseDn, scope, filter, attributes, typesOnly);
        }
    }
}
