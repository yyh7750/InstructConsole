using System.Collections.Generic;
using System.Data.Odbc;
using InstructConsole.Repository.Db;

namespace InstructConsole.Repository.ShipSpec;

/// <summary>초크(계류 통삭구) DB 레코드. 원본 <c>CChockSet</c>([Chock] 테이블) 대응(선박당 다수).</summary>
public sealed record ChockEntity(
    string ShipName, int ChockID, double ChockX, double ChockY, double ChockZ);

/// <summary>초크 DB([Chock]) 조회. 선박명으로 다수.</summary>
public interface IChockRepository
{
    IReadOnlyList<ChockEntity> GetByShipName(string shipName);
}

/// <summary><see cref="IChockRepository"/> 의 ODBC 구현.</summary>
public sealed class ChockRepository : IChockRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public ChockRepository(IDbConnectionFactory connectionFactory) => _connectionFactory = connectionFactory;

    public IReadOnlyList<ChockEntity> GetByShipName(string shipName)
    {
        var chocks = new List<ChockEntity>();

        using OdbcConnection connection = _connectionFactory.Create();
        connection.Open();
        using OdbcCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT [ShipName],[ChockID],[ChockX],[ChockY],[ChockZ] FROM [Chock] WHERE [ShipName] = ? ORDER BY [ChockID]";
        command.Parameters.Add(new OdbcParameter("ShipName", OdbcType.VarChar) { Value = shipName });

        using OdbcDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            chocks.Add(new ChockEntity(
                reader.GetString(0), reader.GetInt32(1),
                reader.GetDouble(2), reader.GetDouble(3), reader.GetDouble(4)));
        }

        return chocks;
    }
}
