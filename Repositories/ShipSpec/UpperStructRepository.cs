using System.Data.Odbc;
using InstructConsole.Repository.Db;

namespace InstructConsole.Repository.ShipSpec;

/// <summary>상부구조(풍압면적 등) DB 레코드. 원본 <c>CUpperStructSet</c>([UpperStruct] 테이블) 대응.</summary>
public sealed record UpperStructEntity(
    string ShipName, string Comment,
    int ShipType, int NoGroup,
    double Loa, double TransArea, double LongArea,
    double LongLineLength, double LongCenter, double SuperStructArea);

/// <summary>상부구조 DB([UpperStruct]) 조회. 선박명으로 1건.</summary>
public interface IUpperStructRepository
{
    UpperStructEntity? GetByShipName(string shipName);
}

/// <summary><see cref="IUpperStructRepository"/> 의 ODBC 구현.</summary>
public sealed class UpperStructRepository : IUpperStructRepository
{
    private const string Columns =
        "[ShipName],[Comment],[ShipType],[NoGroup],[Loa]," +
        "[TransArea],[LongArea],[LongLineLength],[LongCenter],[SuperStructArea]";

    private readonly IDbConnectionFactory _connectionFactory;

    public UpperStructRepository(IDbConnectionFactory connectionFactory) => _connectionFactory = connectionFactory;

    public UpperStructEntity? GetByShipName(string shipName)
    {
        using OdbcConnection connection = _connectionFactory.Create();
        connection.Open();
        using OdbcCommand command = connection.CreateCommand();
        command.CommandText = $"SELECT {Columns} FROM [UpperStruct] WHERE [ShipName] = ?";
        command.Parameters.Add(new OdbcParameter("ShipName", OdbcType.VarChar) { Value = shipName });

        using OdbcDataReader reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        return new UpperStructEntity(
            reader.GetString(0), reader.GetString(1),
            reader.GetInt32(2), reader.GetInt32(3),
            reader.GetDouble(4), reader.GetDouble(5), reader.GetDouble(6),
            reader.GetDouble(7), reader.GetDouble(8), reader.GetDouble(9));
    }
}
