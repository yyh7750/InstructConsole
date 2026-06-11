using System.Data.Odbc;
using InstructConsole.Repository.Db;

namespace InstructConsole.Repository.ShipSpec;

/// <summary>러더 DB 레코드. 원본 <c>CRudderSet</c>([Rudder] 테이블) 대응.</summary>
public sealed record RudderEntity(
    string ShipName, string Comment,
    int RudderType,
    double MaxAngle, double MaxTurningRate,
    double Height, double Chord, double Thickness, double TCRatio,
    double AspectRatio, double TotalArea,
    double Ah, double Falpha, double Te, double Tr, double WakeFraction,
    double Xh, double Xr, double Yr, double Location,
    double FacGamma, double FacSlip, double FacVel, double Gap, double ZRRatio);

/// <summary>러더 DB([Rudder]) 조회. 선박명으로 1건.</summary>
public interface IRudderRepository
{
    RudderEntity? GetByShipName(string shipName);
}

/// <summary><see cref="IRudderRepository"/> 의 ODBC 구현.</summary>
public sealed class RudderRepository : IRudderRepository
{
    private const string Columns =
        "[ShipName],[Comment],[RudderType],[MaxAngle],[MaxTurningRate]," +
        "[Height],[Chord],[Thickness],[TCRatio],[AspectRatio],[TotalArea]," +
        "[Ah],[Falpha],[Te],[Tr],[WakeFraction],[Xh],[Xr],[Yr],[Location]," +
        "[FacGamma],[FacSlip],[FacVel],[Gap],[zRRatio]";

    private readonly IDbConnectionFactory _connectionFactory;

    public RudderRepository(IDbConnectionFactory connectionFactory) => _connectionFactory = connectionFactory;

    public RudderEntity? GetByShipName(string shipName)
    {
        using OdbcConnection connection = _connectionFactory.Create();
        connection.Open();
        using OdbcCommand command = connection.CreateCommand();
        command.CommandText = $"SELECT {Columns} FROM [Rudder] WHERE [ShipName] = ?";
        command.Parameters.Add(new OdbcParameter("ShipName", OdbcType.VarChar) { Value = shipName });

        using OdbcDataReader reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        return new RudderEntity(
            reader.GetString(0), reader.GetString(1),
            reader.GetInt32(2),
            reader.GetDouble(3), reader.GetDouble(4),
            reader.GetDouble(5), reader.GetDouble(6), reader.GetDouble(7), reader.GetDouble(8),
            reader.GetDouble(9), reader.GetDouble(10),
            reader.GetDouble(11), reader.GetDouble(12), reader.GetDouble(13), reader.GetDouble(14), reader.GetDouble(15),
            reader.GetDouble(16), reader.GetDouble(17), reader.GetDouble(18), reader.GetDouble(19),
            reader.GetDouble(20), reader.GetDouble(21), reader.GetDouble(22), reader.GetDouble(23), reader.GetDouble(24));
    }
}
