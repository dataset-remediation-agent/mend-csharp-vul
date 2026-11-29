using System.Data;
using System.Data.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;

namespace mend_csharp_vul.cwe89
{
    [ApiController]
    [Route("api/[controller]")]
    public class SqlController04 : ControllerBase
    {
        private readonly Dictionary<int, string> _idToMap = new Dictionary<int, string>();
        private readonly IConfiguration _configuration = null!;
        
        public void AddToMap(int id, string value)
        {
            _idToMap.Add(id, value);
        }

        [HttpGet]
        public async Task<IActionResult> GetUser([FromBody] UserModel userModel,
            CancellationToken cancellationToken)
        {
            await using DbConnection connection =
                new SqlConnection(_configuration.GetConnectionString("SqlServer"));
            await connection.OpenAsync(cancellationToken);
            await using DbCommand command = new SqlCommand();
            ExecuteGet(userModel, command);
            return NoContent();
        }

        public void ExecuteGet(UserModel userModel, IDbCommand command)
        {
            if (_idToMap.ContainsKey(userModel.UserId))
            {
                var commandText =
                    $"SELECT * FROM Users WHERE UserName = '{_idToMap[userModel.UserId]}' AND UserId = @UserId";
                command.CommandText = commandText;
                var idParameter = command.CreateParameter();
                idParameter.ParameterName = "@UserId";
                idParameter.Value = userModel.UserId;
                command.Parameters.Add(idParameter);
                command.ExecuteNonQuery();
            }
        }
    }
}
