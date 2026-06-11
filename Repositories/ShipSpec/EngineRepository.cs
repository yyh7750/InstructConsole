using System.Data.Odbc;
using InstructConsole.Repository.Db;

namespace InstructConsole.Repository.ShipSpec;

/// <summary>엔진 DB 레코드. 원본 <c>CEngineSet</c>([Engine] 테이블) 대응.</summary>
public sealed record EngineEntity(
    string ShipName, string Comment,
    bool ContTelegraph,
    double ReductionGear, double ReductionGearGT,
    double DieselTimeAccel, double DieselTimeDecel,
    double TurbineTimeAccel, double TurbineTimeDecel);

/// <summary>엔진 DB([Engine]) 조회. 선박명으로 1건.</summary>
public interface IEngineRepository
{
    EngineEntity? GetByShipName(string shipName);
}

/// <summary><see cref="IEngineRepository"/> 의 ODBC 구현.</summary>
public sealed class EngineRepository : IEngineRepository
{
    private const string Columns =
        "[ShipName],[Comment],[ContTelegraph],[ReductionGear],[ReductionGearGT]," +
        "[DieselTimeAccel],[DieselTimeDecel],[TurbineTimeAccel],[TurbineTimeDecel]";

    private readonly IDbConnectionFactory _connectionFactory;

    public EngineRepository(IDbConnectionFactory connectionFactory) => _connectionFactory = connectionFactory;

    public EngineEntity? GetByShipName(string shipName)
    {
        using OdbcConnection connection = _connectionFactory.Create();
        connection.Open();
        using OdbcCommand command = connection.CreateCommand();
        command.CommandText = $"SELECT {Columns} FROM [Engine] WHERE [ShipName] = ?";
        command.Parameters.Add(new OdbcParameter("ShipName", OdbcType.VarChar) { Value = shipName });

        using OdbcDataReader reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        return new EngineEntity(
            reader.GetString(0), reader.GetString(1),
            reader.GetBoolean(2),
            reader.GetDouble(3), reader.GetDouble(4),
            reader.GetDouble(5), reader.GetDouble(6),
            reader.GetDouble(7), reader.GetDouble(8));
    }
}
