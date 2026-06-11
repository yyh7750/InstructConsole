using System.Collections.Generic;
using System.Data.Odbc;
using InstructConsole.Models.Scenario;
using InstructConsole.Repository.Db;

namespace InstructConsole.Repository.Scenario;

/// <summary>
/// <see cref="IScenarioRepository"/> 의 ODBC 구현. 원본 <c>CScenarioSet</c>/<c>CScenarioShipsSet</c> 대응.
/// </summary>
public sealed class ScenarioRepository : IScenarioRepository
{
    private const string ScenarioColumns =
        "[ScenarioID],[ShipName],[Comment],[HarborName],[PositionName],[TimeInterval],[SaveStep],[SimSpeed]," +
        "[StartTime],[RecordTime],[ControlMode],[Weather],[Visibility],[DayCondition]," +
        "[WindControl],[WindDir],[WindSpeed],[WindNoise]," +
        "[WaveControl],[WaveDir],[WaveHeight],[WaveFile]," +
        "[CurrentControl],[CurrentDir],[CurrentSpeed],[CurrentHeight],[CurrentFile]," +
        "[DepthControl],[Depth],[EnginePort],[EngineStbd],[EngineMode],[EngineSel]";

    private readonly IDbConnectionFactory _connectionFactory;

    public ScenarioRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public IReadOnlyList<string> GetAllScenarioIds()
    {
        var ids = new List<string>();

        using OdbcConnection connection = _connectionFactory.Create();
        connection.Open();
        using OdbcCommand command = connection.CreateCommand();
        command.CommandText = "SELECT [ScenarioID] FROM [Scenario] ORDER BY [ScenarioID]";

        using OdbcDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            ids.Add(reader.GetString(0));
        }

        return ids;
    }

    public ScenarioEntity? GetById(string scenarioId)
    {
        using OdbcConnection connection = _connectionFactory.Create();
        connection.Open();
        using OdbcCommand command = connection.CreateCommand();
        command.CommandText = $"SELECT {ScenarioColumns} FROM [Scenario] WHERE [ScenarioID] = ?";
        command.Parameters.Add(new OdbcParameter("ScenarioID", OdbcType.VarChar) { Value = scenarioId });

        using OdbcDataReader reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        return new ScenarioEntity(
            ScenarioID: reader.GetString(0),
            ShipName: reader.GetString(1),
            Comment: reader.GetString(2),
            HarborName: reader.GetString(3),
            PositionName: reader.GetString(4),
            TimeInterval: reader.GetDouble(5),
            SaveStep: reader.GetInt32(6),
            SimSpeed: reader.GetInt32(7),
            StartTime: reader.GetDateTime(8),
            RecordTime: reader.GetDateTime(9),
            ControlMode: reader.GetBoolean(10),
            Weather: reader.GetInt32(11),
            Visibility: reader.GetDouble(12),
            DayCondition: reader.GetInt32(13),
            WindControl: reader.GetBoolean(14),
            WindDir: reader.GetDouble(15),
            WindSpeed: reader.GetDouble(16),
            WindNoise: reader.GetBoolean(17),
            WaveControl: reader.GetBoolean(18),
            WaveDir: reader.GetDouble(19),
            WaveHeight: reader.GetDouble(20),
            WaveFile: reader.GetString(21),
            CurrentControl: reader.GetBoolean(22),
            CurrentDir: reader.GetDouble(23),
            CurrentSpeed: reader.GetDouble(24),
            CurrentHeight: reader.GetDouble(25),
            CurrentFile: reader.GetString(26),
            DepthControl: reader.GetBoolean(27),
            Depth: reader.GetDouble(28),
            EnginePort: reader.GetDouble(29),
            EngineStbd: reader.GetDouble(30),
            EngineMode: reader.GetInt32(31),
            EngineSel: reader.GetInt32(32));
    }

    public IReadOnlyList<ScenarioShipEntity> GetShips(string scenarioId)
    {
        var ships = new List<ScenarioShipEntity>();

        using OdbcConnection connection = _connectionFactory.Create();
        connection.Open();
        using OdbcCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT [Group],[ScenarioID],[ShipName],[ShipType] FROM [ScenarioShips] WHERE [ScenarioID] = ?";
        command.Parameters.Add(new OdbcParameter("ScenarioID", OdbcType.VarChar) { Value = scenarioId });

        using OdbcDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            ships.Add(new ScenarioShipEntity(
                Group: reader.GetInt32(0),
                ScenarioID: reader.GetString(1),
                ShipName: reader.GetString(2),
                ShipType: reader.GetString(3)));
        }

        return ships;
    }
}
