using Novell.Directory.Ldap;

namespace mend_csharp_vul.cwe90
{
    public class LdapSetup10
    {
        private readonly ILdapWrapper10 _ldapWrapper;

        public LdapSetup10(ILdapWrapper10 ldapWrapper)
        {
            _ldapWrapper = ldapWrapper;
        }

        public ILdapSearchResults Search(string baseDn, int scope, string filter, string[] attributes, bool typesOnly)
        {
            return _ldapWrapper.Search(baseDn, scope, filter, attributes, typesOnly);
        }
    }
}
