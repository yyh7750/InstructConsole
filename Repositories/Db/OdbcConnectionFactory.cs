using System.Data.Odbc;

namespace InstructConsole.Repository.Db;

/// <summary>ODBC 연결 문자열로 <see cref="OdbcConnection"/> 을 생성하는 기본 구현.</summary>
public sealed class OdbcConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public OdbcConnectionFactory(DatabaseOptions options)
    {
        _connectionString = options.ConnectionString;
    }

    public OdbcConnection Create() => new(_connectionString);
}
