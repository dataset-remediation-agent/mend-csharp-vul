using mend_csharp_vul.cwe89;
using mend_csharp_vul.Tests.mocks;

namespace mend_csharp_vul.Tests.cwe89;

[TestFixture]
public class SqlController02Tests
{
    [Test]
    public void GetUser_ValidInput_ReturnsOkResult()
    {
        // Arrange
        var userModel = new UserModel { UserName = "TestUser" };
        var controller = new SqlController02();
        var command = new MockDbCommand();

        // Act
        controller.ExecuteInsert(userModel, command);

        // Assert
        var expectedCommandText = "INSERT INTO Users (UserName) Values ('TestUser')";
        Assert.IsTrue(SqlTestUtility.IsQueryValid(expectedCommandText, command));
    }


}
