using System.Data.Odbc;
using InstructConsole.Repository.Db;

namespace InstructConsole.Repository.ShipSpec;

/// <summary>선체 DB 레코드. 원본 <c>CHullSet</c>([Hull] 테이블) 대응.</summary>
public sealed record HullEntity(
    string ShipName, string Comment,
    double Lpp, double Lwl, double Breadth, double BowDraft, double SternDraft,
    double Cb, double Cm, double Cwp, double GM, double KG,
    double Kxx, double Kzz, double LCG, double LCB,
    int Afterbody, double BulbousArea, double BulbousHeight,
    double HalfEntrance, double TransomArea, double WetArea);

/// <summary>선체 DB([Hull]) 조회. 선박명으로 1건.</summary>
public interface IHullRepository
{
    HullEntity? GetByShipName(string shipName);
}

/// <summary><see cref="IHullRepository"/> 의 ODBC 구현.</summary>
public sealed class HullRepository : IHullRepository
{
    private const string Columns =
        "[ShipName],[Comment],[Lpp],[Lwl],[Breadth],[BowDraft],[SternDraft]," +
        "[Cb],[Cm],[Cwp],[GM],[KG],[Kxx],[Kzz],[LCG],[LCB]," +
        "[Afterbody],[BulbousArea],[BulbousHeight],[HalfEntrance],[TransomArea],[WetArea]";

    private readonly IDbConnectionFactory _connectionFactory;

    public HullRepository(IDbConnectionFactory connectionFactory) => _connectionFactory = connectionFactory;

    public HullEntity? GetByShipName(string shipName)
    {
        using OdbcConnection connection = _connectionFactory.Create();
        connection.Open();
        using OdbcCommand command = connection.CreateCommand();
        command.CommandText = $"SELECT {Columns} FROM [Hull] WHERE [ShipName] = ?";
        command.Parameters.Add(new OdbcParameter("ShipName", OdbcType.VarChar) { Value = shipName });

        using OdbcDataReader reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        return new HullEntity(
            reader.GetString(0), reader.GetString(1),
            reader.GetDouble(2), reader.GetDouble(3), reader.GetDouble(4), reader.GetDouble(5), reader.GetDouble(6),
            reader.GetDouble(7), reader.GetDouble(8), reader.GetDouble(9), reader.GetDouble(10), reader.GetDouble(11),
            reader.GetDouble(12), reader.GetDouble(13), reader.GetDouble(14), reader.GetDouble(15),
            reader.GetInt32(16), reader.GetDouble(17), reader.GetDouble(18),
            reader.GetDouble(19), reader.GetDouble(20), reader.GetDouble(21));
    }
}
