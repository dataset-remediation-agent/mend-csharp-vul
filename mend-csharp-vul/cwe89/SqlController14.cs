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
    public class SqlController14 : ControllerBase
    {
        private const string UsernamePattern = "^[A-Za-z][A-Za-z0-9_]{2,19}$";
        private const string TableName = "Users";
        private const string ColumnName = "UserName";
        private readonly IConfiguration? _configuration;

        public SqlController14(IConfiguration? configuration)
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
            string normalizedUsername = NormalizeUsername(userModel.UserName);

            string NormalizeUsername(string? userName)
            {
                Debug.Assert(userName != null, nameof(userName) + " != null");
                return userName.Trim().ToLower().Replace("&", "_");
            }

            bool IsValidUsername(string username)
            {
                var usernameRegex = new Regex(UsernamePattern);
                return usernameRegex.IsMatch(username);
            }

            if (IsValidUsername(normalizedUsername))
            {
                string commandText = BuildInsertQuery(normalizedUsername);
                command.CommandText = commandText;

                var usernameParameter = command.CreateParameter();
                usernameParameter.ParameterName = "@UserName";
                usernameParameter.Value = normalizedUsername;
                command.Parameters.Add(usernameParameter);

                command.ExecuteNonQuery();
                return commandText;
            }

            return null;
        }

        private static string BuildInsertQuery(string normalizedUsername)
        {
            return $"INSERT INTO {TableName} ({ColumnName}) VALUES (@UserName)";
        }
    }
}
