using mend_csharp_vul.cwe89;
using mend_csharp_vul.Tests.mocks;

namespace mend_csharp_vul.Tests.cwe89;

[TestFixture]
public class SqlController04Tests
{
    [Test]
    public void GetUser_ValidInput_ReturnsOkResult()
    {
        // Arrange
        var mockCommand = new MockDbCommand();
        var userModel = new UserModel { UserName = "TestUser", UserId = 1};
        var controller = new SqlController04();
        controller.AddToMap(1, "TestUser");

        // Act
        controller.ExecuteGet(userModel, mockCommand);

        // Assert
        string expectedQuery = "SELECT * FROM Users WHERE UserName = 'TestUser' AND UserId = '1'";
        Assert.IsTrue(SqlTestUtility.IsQueryValid(expectedQuery, mockCommand));
    }
}
