using System.Data.Odbc;
using InstructConsole.Repository.Db;

namespace InstructConsole.Repository.ShipSpec;

/// <summary>앵커 DB 레코드. 원본 <c>CAnchorSet</c>([Anchor] 테이블) 대응.</summary>
public sealed record AnchorEntity(
    string ShipName, string Comment,
    double Weight, double LineWeight, double Length, double DropSpeed,
    double AnchorHoleX, double AnchorHoleY, double AnchorHoleZ);

/// <summary>앵커 DB([Anchor]) 조회. 선박명으로 1건.</summary>
public interface IAnchorRepository
{
    AnchorEntity? GetByShipName(string shipName);
}

/// <summary><see cref="IAnchorRepository"/> 의 ODBC 구현.</summary>
public sealed class AnchorRepository : IAnchorRepository
{
    private const string Columns =
        "[ShipName],[Comment],[Weight],[LineWeight],[Length],[DropSpeed]," +
        "[AnchorHoleX],[AnchorHoleY],[AnchorHoleZ]";

    private readonly IDbConnectionFactory _connectionFactory;

    public AnchorRepository(IDbConnectionFactory connectionFactory) => _connectionFactory = connectionFactory;

    public AnchorEntity? GetByShipName(string shipName)
    {
        using OdbcConnection connection = _connectionFactory.Create();
        connection.Open();
        using OdbcCommand command = connection.CreateCommand();
        command.CommandText = $"SELECT {Columns} FROM [Anchor] WHERE [ShipName] = ?";
        command.Parameters.Add(new OdbcParameter("ShipName", OdbcType.VarChar) { Value = shipName });

        using OdbcDataReader reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        return new AnchorEntity(
            reader.GetString(0), reader.GetString(1),
            reader.GetDouble(2), reader.GetDouble(3), reader.GetDouble(4), reader.GetDouble(5),
            reader.GetDouble(6), reader.GetDouble(7), reader.GetDouble(8));
    }
}
