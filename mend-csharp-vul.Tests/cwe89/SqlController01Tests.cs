using mend_csharp_vul.cwe89;
using mend_csharp_vul.Tests.mocks;

namespace mend_csharp_vul.Tests.cwe89;
[TestFixture]
public class SqlController01Tests
{
    [Test]
    public void ExecuteInsert_ShouldCorrectlyInsertUser()
    {
        // Arrange
        var userModel = new UserModel { UserName = "TestUser" };
        var command = new MockDbCommand();

        var sqlController = new SqlController01();

        // Act
        sqlController.ExecuteInsert(userModel, command);

        // Assert
        string expectedQuery = "INSERT INTO Users (UserName) Values ('TestUser')";
        Assert.IsTrue(SqlTestUtility.IsQueryValid(expectedQuery, command));
    }
}
