using mend_csharp_vul.cwe502;

namespace mend_csharp_vul.Tests.cwe502
{
    public class DataControllerTests
    {
        [Test]
        public void TestDataController01()
        {
            var controller = new DataController01();
            UserData originalUserData = UserUtils.GetTestUser();
            
            // Act
            string result = controller.Load(UserUtils.SerializeUser(originalUserData));

            // Assert
            StringAssert.Contains(originalUserData.Email, result);
            StringAssert.Contains(originalUserData.Username, result);

        }
    }
}
