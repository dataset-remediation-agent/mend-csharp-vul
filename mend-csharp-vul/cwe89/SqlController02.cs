using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;

namespace mend_csharp_vul.cwe89
{
    [ApiController]
    [Route("api/[controller]")]
    public class SqlController02 : ControllerBase
    {
        private readonly IConfiguration? _configuration = null;
        [HttpGet]
        public async Task<IActionResult> InsertUser([FromBody] UserModel userModel, CancellationToken cancellationToken)
        {
            if (_configuration == null)
            {
                throw new InvalidOperationException("Configuration is not initialized.");
            }

            await using DbConnection connection = new SqlConnection(_configuration.GetConnectionString("SqlServer"));
            await connection.OpenAsync(cancellationToken);
            await using DbCommand command = connection.CreateCommand();
            ExecuteInsert(userModel, command);
            return NoContent();
        }

        public void ExecuteInsert(UserModel userModel, IDbCommand command)
        {
            var usernameRegex = new Regex("^[A-Za-z][A-Za-z0-9_]{2,19}$");

            Debug.Assert(userModel.UserName != null, "userModel.UserName != null");
            if (usernameRegex.IsMatch(userModel.UserName))
            {
                var commandText = "INSERT INTO Users (UserName) Values (@UserName)";
                command.CommandText = commandText;

                var parameter = command.CreateParameter();
                parameter.ParameterName = "@UserName";
                parameter.Value = userModel.UserName;
                command.Parameters.Add(parameter);

                command.ExecuteNonQuery();
            }
        }
    }
}
