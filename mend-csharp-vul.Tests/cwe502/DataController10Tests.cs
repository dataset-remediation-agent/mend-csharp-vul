using mend_csharp_vul.cwe502;

namespace mend_csharp_vul.Tests.cwe502
{
    public class DataController10Tests
    {
        [Test]
        public void TestDataController10()
        {
            var controller = new DataController10();
            UserData originalUserData = UserUtils.GetTestUser();
            
            // Act
            string result = controller.Load(UserUtils.SerializeUser(originalUserData));

            // Assert
            StringAssert.Contains(originalUserData.Email, result);
            StringAssert.Contains(originalUserData.Username, result);
        }
    }
}
