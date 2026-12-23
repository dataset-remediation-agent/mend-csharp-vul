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
    public class SqlController03 : ControllerBase
    {
        private readonly IConfiguration? _configuration = null;
        [HttpGet]
        public async Task<IActionResult> GetUser([FromBody] UserModel userModel, CancellationToken cancellationToken)
        {
            await using DbConnection connection = new SqlConnection(_configuration.GetConnectionString("SqlServer"));
            await connection.OpenAsync(cancellationToken);
            await using DbCommand command = new SqlCommand();
            ExecuteGet(userModel, command);
            return NoContent();
        }

        public void ExecuteGet(UserModel userModel, IDbCommand command)
        {
            var usernameRegex = new Regex("^[A-Za-z][A-Za-z0-9_]{2,19}$");

            Debug.Assert(userModel.UserName != null, "userModel.UserName != null");
            if (usernameRegex.IsMatch(userModel.UserName))
            {
                command.CommandText = "SELECT * FROM Users WHERE UserName = @UserName AND UserId = @UserId";
                var nameParameter = command.CreateParameter();
                nameParameter.ParameterName = "@UserName";
                nameParameter.DbType = DbType.AnsiString;
                nameParameter.Value = userModel.UserName;
                command.Parameters.Add(nameParameter);
                var idParameter = command.CreateParameter();
                idParameter.ParameterName = "@UserId";
                idParameter.Value = userModel.UserId;
                command.Parameters.Add(idParameter);
                command.ExecuteNonQuery();
            }
        }
    }
}
