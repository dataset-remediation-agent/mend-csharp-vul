using Novell.Directory.Ldap;

namespace mend_csharp_vul.cwe90
{
    public class LdapWrapper3 : ILdapWrapper3
    {
        private readonly LdapConnection _connection;

        public LdapWrapper3(LdapConnection connection)
        {
            _connection = connection;
        }

        public ILdapSearchResults Search(string baseDn, int scope, string filter, string[] attributes, bool typesOnly)
        {
            return _connection.Search(baseDn, scope, filter, attributes, typesOnly);
        }
    }
}
