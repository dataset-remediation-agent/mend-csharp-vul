using mend_csharp_vul.cwe89;
using mend_csharp_vul.Tests.mocks;

namespace mend_csharp_vul.Tests.cwe89
{
    [TestFixture]
    public class SqlController15Tests
    {
        [Test]
        public Task InsertUser_CreatesNewUser()
        {
            // Arrange
            var userModel = new UserModel { UserName = "TestUser%%%1" };
            var command = new MockDbCommand();

            var sqlController = new SqlController15(null);

            // Act
            sqlController.ExecuteInsert(userModel, command);

            // Assert
            string expectedQuery = "INSERT INTO Users (UserName) VALUES ('testuser_1')";
            Assert.IsTrue(SqlTestUtility.IsQueryValid(expectedQuery, command));
            return Task.CompletedTask;
        }
    }
}
