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
    public class SqlController08 : ControllerBase
    {
        private readonly IConfiguration? _configuration;

        public SqlController08(IConfiguration? configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> InsertUser([FromBody] UserModel userModel, CancellationToken cancellationToken)
        {
            // Use SQLiteConnection instead of SqlConnection
            await using DbConnection connection = new SQLiteConnection(_configuration.GetConnectionString("SQLite"));
            await connection.OpenAsync(cancellationToken);

            // Use SQLiteCommand instead of SqlCommand
            await using DbCommand command = new SQLiteCommand();
            command.Connection = connection;
            ExecuteInsert(userModel, command);

            return NoContent();
        }

        public string? ExecuteInsert(UserModel userModel, IDbCommand command)
        {
            if (IsValidUsername(userModel.UserName))
            {
                string commandText = $"INSERT INTO Users (UserName) VALUES ('{userModel.UserName}')";
                command.CommandText = commandText;
                command.ExecuteNonQuery();
                return commandText;
            }

            return null;
        }

        private static bool IsValidUsername(string? username)
        {
            var usernameRegex = new Regex("^[A-Za-z][A-Za-z0-9_]{2,19}$");
            Debug.Assert(username != null, nameof(username) + " != null");
            return usernameRegex.IsMatch(username);
        }
    }
}
