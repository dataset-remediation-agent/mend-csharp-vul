using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Data.Common;
using System.Data.SQLite;
using System.Diagnostics;

namespace mend_csharp_vul.cwe89
{
    [ApiController]
    [Route("api/[controller]")]
    public class SqlController09 : ControllerBase
    {
        private readonly IConfiguration? _configuration;

        public SqlController09(IConfiguration? configuration)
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

        public string ExecuteInsert(UserModel userModel, IDbCommand command)
        {
            string normalizedUserName = NormalizeUsername(userModel.UserName);
            string commandText = "INSERT INTO Users (UserName) VALUES (@UserName)";
            command.CommandText = commandText;

            IDbDataParameter userNameParameter = command.CreateParameter();
            userNameParameter.ParameterName = "@UserName";
            userNameParameter.Value = normalizedUserName;
            command.Parameters.Add(userNameParameter);

            command.ExecuteNonQuery();
            return commandText;
        }

        private string NormalizeUsername(string? userName)
        {
            Debug.Assert(userName != null, nameof(userName) + " != null");
            return userName.Trim().ToLower().Replace("--", ".");
        }
    }
}
