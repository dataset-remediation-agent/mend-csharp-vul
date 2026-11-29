using Novell.Directory.Ldap;

namespace mend_csharp_vul.cwe90
{
    public class LdapSetup6
    {
        private readonly ILdapWrapper6 _ldapWrapper;

        public LdapSetup6(ILdapWrapper6 ldapWrapper)
        {
            _ldapWrapper = ldapWrapper;
        }

        public ILdapSearchResults Search(string baseDn, int scope, string filter, string[] attributes, bool typesOnly)
        {
            return _ldapWrapper.Search(baseDn, scope, filter, attributes, typesOnly);
        }
    }
}
