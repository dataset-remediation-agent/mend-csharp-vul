using mend_csharp_vul.cwe502;

namespace mend_csharp_vul.Tests.cwe502
{
    public class DataController04Tests
    {
        [Test]
        public void TestDataController04()
        {
            var controller = new DataController04();
            UserData originalUserData = UserUtils.GetTestUser();
            
            // Act
            string result = controller.Load(UserUtils.SerializeUser(originalUserData));

            // Assert
            StringAssert.Contains(originalUserData.Email, result);
            StringAssert.Contains(originalUserData.Username, result);
        }
    }
}
