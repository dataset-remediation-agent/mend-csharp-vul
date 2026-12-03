using System.Data;
using System.Data.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;

namespace mend_csharp_vul.cwe89
{
    [ApiController]
    [Route("api/[controller]")]
    public class SqlController01 : ControllerBase
    {
        private readonly IConfiguration? _configuration = null;

        [HttpGet]
        public async Task<IActionResult> InsertUser([FromBody] UserModel userModel, CancellationToken cancellationToken)
        {
            await using DbConnection connection = new SqlConnection(_configuration.GetConnectionString("SqlServer"));
            await connection.OpenAsync(cancellationToken);
            await using DbCommand command = new SqlCommand();
            ExecuteInsert(userModel, command);
            return NoContent();
        }

        public void ExecuteInsert(UserModel userModel, IDbCommand command)
        {
            var commandText = "INSERT INTO Users (UserName) Values (@UserName)";
            var parameter = command.CreateParameter();
            parameter.ParameterName = "@UserName";
            parameter.Value = userModel.UserName;
            command.Parameters.Add(parameter);
            command.CommandText = commandText;
            command.ExecuteNonQuery();
        }
    }
}
