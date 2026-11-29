using System.Data;
using Microsoft.Data.SqlClient;

namespace mend_csharp_vul.Tests.mocks;

public class MockDbCommand : IDbCommand
{
    private SqlCommand _sqlCommand = new SqlCommand();

    public void Dispose()
    {
        throw new NotImplementedException();
    }

    public void Cancel()
    {
        throw new NotImplementedException();
    }

    public IDbDataParameter CreateParameter()
    {
        return _sqlCommand.CreateParameter();
    }

    public int ExecuteNonQuery()
    {
        return 0;
    }

    public IDataReader ExecuteReader()
    {
        throw new NotImplementedException();
    }

    public IDataReader ExecuteReader(CommandBehavior behavior)
    {
        throw new NotImplementedException();
    }

    public object? ExecuteScalar()
    {
        throw new NotImplementedException();
    }

    public void Prepare()
    {
        throw new NotImplementedException();
    }

    public string CommandText
    {
        get =>  _sqlCommand.CommandText;
        set => _sqlCommand.CommandText = value;
    }

    public int CommandTimeout { get; set; }
    public CommandType CommandType { get; set; }
    public IDbConnection? Connection { get; set; }
    public IDataParameterCollection Parameters => _sqlCommand.Parameters;

    public IDbTransaction? Transaction { get; set; }
    public UpdateRowSource UpdatedRowSource { get; set; }
}
