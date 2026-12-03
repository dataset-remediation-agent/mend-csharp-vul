using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Data.Common;
using System.Data.SQLite;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace mend_csharp_vul.cwe89
{
    [ApiController]
    [Route("api/[controller]")]
    public class SqlController15 : ControllerBase
    {
        private const string UsernamePattern = "^[A-Za-z][A-Za-z0-9_]{2,19}$";
        private const string TableName = "Users";
        private const string ColumnName = "UserName";
        private readonly IConfiguration? _configuration;

        public SqlController15(IConfiguration? configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> InsertUser([FromBody] UserModel userModel, CancellationToken cancellationToken)
        {
            await using DbConnection connection = new SQLiteConnection(_configuration.GetConnectionString("SQLite"));
            await connection.OpenAsync(cancellationToken);
            await using DbCommand command = new SQLiteCommand();
            command.Connection = connection;
            ExecuteInsert(userModel, command);

            return NoContent();
        }

        public string? ExecuteInsert(UserModel userModel, IDbCommand command)
        {
            var normalizedUsername = NormalizeUsername(userModel.UserName);

            if (!IsValidUsername(normalizedUsername)) return null;
            var commandText = BuildInsertQuery();
            command.CommandText = commandText;
            command.Parameters.Clear();
            var usernameParameter = command.CreateParameter();
            usernameParameter.ParameterName = "@username";
            usernameParameter.Value = normalizedUsername;
            command.Parameters.Add(usernameParameter);
            command.ExecuteNonQuery();
            return commandText;

            bool IsValidUsername(string username)
            {
                var usernameRegex = new Regex(UsernamePattern);
                return usernameRegex.IsMatch(username);
            }

            string NormalizeUsername(string? userName)
            {
                Debug.Assert(userName != null, nameof(userName) + " != null");
                return userName.Trim().ToLower().Replace("%%%", "_");
            }
        }

        private static string BuildInsertQuery()
        {
            return $"INSERT INTO {TableName} ({ColumnName}) VALUES (@username)";
        }
    }
}
