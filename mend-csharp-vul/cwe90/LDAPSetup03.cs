using Novell.Directory.Ldap;

namespace mend_csharp_vul.cwe90
{
    public class LdapSetup3
    {
        private readonly ILdapWrapper3 _ldapWrapper;

        public LdapSetup3(ILdapWrapper3 ldapWrapper)
        {
            _ldapWrapper = ldapWrapper;
        }

        public ILdapSearchResults Search(string baseDn, int scope, string filter, string[] attributes, bool typesOnly)
        {
            return _ldapWrapper.Search(baseDn, scope, filter, attributes, typesOnly);
        }
    }
}
