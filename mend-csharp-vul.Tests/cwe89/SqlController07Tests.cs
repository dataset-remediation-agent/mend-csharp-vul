using mend_csharp_vul.cwe89;
using mend_csharp_vul.Tests.mocks;

namespace mend_csharp_vul.Tests.cwe89
{
    [TestFixture]
    public class SqlController07Tests
    {
        [Test]
        public Task InsertUser_CreatesNewUser()
        {
            // Arrange
            var userModel = new UserModel { UserName = "TestUser" };
            var command = new MockDbCommand();

            var sqlController = new SqlController07(null);

            // Act
            sqlController.ExecuteInsert(userModel, command);

            // Assert
            string expectedQuery = "INSERT INTO Users (UserName) VALUES ('TestUser')";
            Assert.IsTrue(SqlTestUtility.IsQueryValid(expectedQuery, command));
            return Task.CompletedTask;
        }
    }
}
