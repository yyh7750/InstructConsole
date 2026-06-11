using System.Collections.Generic;
using System.Data.Odbc;
using InstructConsole.Models.OwnShip;
using InstructConsole.Repository.Db;

namespace InstructConsole.Repository.OwnShip;

/// <summary>
/// <see cref="IOwnShipRepository"/> 의 ODBC 구현. 원본 <c>COwnShipSet</c>([OwnShip], snapshot) 대응.
/// </summary>
public sealed class OwnShipRepository : IOwnShipRepository
{
    private const string SelectColumns =
        "[ShipName],[ShipID],[Bow3D],[ShipType],[EngineType],[HullType]," +
        "[ManeuverDevType],[MaxSpeed],[NoAnchor],[NoWinch],[BowThruster],[SternThruster]";

    private readonly IDbConnectionFactory _connectionFactory;

    public OwnShipRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public IReadOnlyList<string> GetAllShipNames()
    {
        var names = new List<string>();

        using OdbcConnection connection = _connectionFactory.Create();
        connection.Open();
        using OdbcCommand command = connection.CreateCommand();
        command.CommandText = "SELECT [ShipName] FROM [OwnShip] ORDER BY [ShipName]";

        using OdbcDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            names.Add(reader.GetString(0));
        }

        return names;
    }

    public OwnShipEntity? GetByName(string shipName)
    {
        using OdbcConnection connection = _connectionFactory.Create();
        connection.Open();
        using OdbcCommand command = connection.CreateCommand();
        command.CommandText = $"SELECT {SelectColumns} FROM [OwnShip] WHERE [ShipName] = ?";
        command.Parameters.Add(new OdbcParameter("ShipName", OdbcType.VarChar) { Value = shipName });

        using OdbcDataReader reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        return new OwnShipEntity(
            ShipName: reader.GetString(0),
            ShipID: reader.GetString(1),
            Bow3D: reader.GetString(2),
            ShipType: reader.GetInt32(3),
            EngineType: reader.GetInt32(4),
            HullType: reader.GetInt32(5),
            ManeuverDevType: reader.GetInt32(6),
            MaxSpeed: reader.GetDouble(7),
            NoAnchor: reader.GetInt32(8),
            NoWinch: reader.GetInt32(9),
            BowThruster: reader.GetBoolean(10),
            SternThruster: reader.GetBoolean(11));
    }
}
