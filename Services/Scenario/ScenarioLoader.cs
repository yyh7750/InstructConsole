using InstructConsole.Models.Environment;
using InstructConsole.Models.Scenario;
using InstructConsole.Models.Traffic;
using InstructConsole.Repository.Scenario;
using InstructConsole.Services.Core;

namespace InstructConsole.Services.Scenario;

/// <summary>
/// <see cref="IScenarioLoader"/> 의 기본 구현. <see cref="IScenarioRepository"/> 로 시나리오를 읽어
/// 엔진의 환경 설정(<see cref="IInstructor.SetEnvironment"/>)과 교통선(<see cref="IInstructor.SetTrafficShips"/>)에 반영한다.
/// </summary>
/// <remarks>
/// 교통선 분류는 인덱스 분할(tugCount) 대신 <see cref="TrafficShip.ShipType"/> 기반이 견고하므로,
/// 예인선은 <see cref="TrafficShipType.Tug"/> 로 표시하고 <c>SetTrafficShips(..., tugCount: 0)</c> 로 전달한다.
/// 자선 제원(OwnShip/Hull 등) 적용과 시나리오 자동 시작은 이후 단계.
/// </remarks>
public sealed class ScenarioLoader : IScenarioLoader
{
    private readonly IScenarioRepository _scenarioRepository;
    private readonly IInstructor _instructor;

    public ScenarioLoader(IScenarioRepository scenarioRepository, IInstructor instructor)
    {
        _scenarioRepository = scenarioRepository;
        _instructor = instructor;
    }

    public IReadOnlyList<string> GetScenarioIds() => _scenarioRepository.GetAllScenarioIds();

    public bool Load(string scenarioId)
    {
        ScenarioEntity? scenario = _scenarioRepository.GetById(scenarioId);
        if (scenario is null)
        {
            return false;
        }

        _instructor.SetEnvironment(ToEnvironmentCommand(scenario));

        IReadOnlyList<ScenarioShipEntity> scenarioShips = _scenarioRepository.GetShips(scenarioId);
        TrafficShip[] ships = ToTrafficShips(scenarioShips);
        _instructor.SetTrafficShips(ships, tugCount: 0);   // ShipType 기반 분류

        return true;
    }

    /// <summary>시나리오의 환경 설정값을 엔진 환경 지령으로 변환.</summary>
    private static EnvironmentCommand ToEnvironmentCommand(ScenarioEntity s) => new()
    {
        WaveHeight = s.WaveHeight,
        WaveDir = s.WaveDir,
        InstructWave = s.WaveControl,
        WindSpeed = s.WindSpeed,
        WindDir = s.WindDir,
        InstructWind = s.WindControl,
        WindNoise = s.WindNoise,
        CurrentSpeed = s.CurrentSpeed,
        CurrentDir = s.CurrentDir,
        CurrentHeight = s.CurrentHeight,
        InstructCurrent = s.CurrentControl,
        WaterDepth = s.Depth,
        InstructDepth = s.DepthControl,
    };

    /// <summary>시나리오 소속 선박 목록을 교통선 배열로 변환(이름/종류만; 위치·제원은 이후 단계).</summary>
    private static TrafficShip[] ToTrafficShips(IReadOnlyList<ScenarioShipEntity> scenarioShips)
    {
        var ships = new TrafficShip[scenarioShips.Count];
        for (int i = 0; i < scenarioShips.Count; i++)
        {
            ScenarioShipEntity s = scenarioShips[i];
            bool isTug = string.Equals(s.ShipType, "Tug", StringComparison.OrdinalIgnoreCase);
            ships[i] = new TrafficShip
            {
                ShipName = s.ShipName,
                ShipTypeName = s.ShipType,
                ShipType = (ushort)(isTug ? TrafficShipType.Tug : TrafficShipType.Ship),
            };
        }
        return ships;
    }
}
