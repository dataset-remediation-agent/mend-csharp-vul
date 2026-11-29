using System.Text;
using mend_csharp_vul.cwe502;
using Newtonsoft.Json;

namespace mend_csharp_vul.Tests.cwe502;

public class UserUtils
{
    public static string SerializeUser(UserData userData)
    {
        // Serialize UserModel to JSON
        string jsonData = JsonConvert.SerializeObject(userData);
        // Encode JSON string to Base64
        string base64Data = Convert.ToBase64String(Encoding.UTF8.GetBytes(jsonData));
        return base64Data;
    }

    public static UserData GetTestUser()
    {
        return new UserData("testUser", "testUser@testemail.com");
    }
}
