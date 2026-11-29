using System.Text.Json;

namespace mend_csharp_vul.cwe502;

public class UserData
{

    public string Username { get; set; }
    public string Email { get; set; }

    public UserData() { }

    public UserData(string username, string email)
    {
        Username = username;
        Email = email;
    }

    public override string ToString()
    {
        return $"User{{username='{Username}', email='{Email}'}}";
    }
}
