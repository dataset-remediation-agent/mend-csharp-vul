using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Data.Common;
using System.Data.SQLite;


namespace mend_csharp_vul.cwe89
{
    [ApiController]
    [Route("api/[controller]")]
    public class SqlController07 : ControllerBase
    {
        private readonly IConfiguration? _configuration;

        public SqlController07(IConfiguration? configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> InsertUser([FromBody] UserModel userModel,
            CancellationToken cancellationToken)
        {
            // Use SQLiteConnection instead of SqlConnection
            await using DbConnection connection =
                new SQLiteConnection(_configuration.GetConnectionString("SQLite"));
            await connection.OpenAsync(cancellationToken);

            // Use SQLiteCommand instead of SqlCommand
            await using DbCommand command = new SQLiteCommand();
            command.Connection = connection;
            ExecuteInsert(userModel, command);

            return NoContent();
        }

        public string ExecuteInsert(UserModel userModel, IDbCommand command)
        {
            string commandText = $"INSERT INTO {GetTable()} VALUES (@UserName)";
            command.CommandText = commandText;

            var userNameParameter = command.CreateParameter();
            userNameParameter.ParameterName = "@UserName";
            userNameParameter.Value = userModel.UserName;
            command.Parameters.Clear();
            command.Parameters.Add(userNameParameter);

            command.ExecuteNonQuery();
            return commandText;
        }

        private string GetTable()
        {
            return "Users (UserName)";
        }
    }
}
