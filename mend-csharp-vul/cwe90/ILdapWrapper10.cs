using Novell.Directory.Ldap;

namespace mend_csharp_vul.cwe90
{
    public interface ILdapWrapper10
    {
        ILdapSearchResults Search(string baseDn, int scope, string filter, string[] attributes, bool typesOnly);
    }
}
