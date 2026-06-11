namespace InstructConsole.Models.Scenario;

/// <summary>
/// 시나리오 소속 선박 DB 레코드. 원본 <c>CScenarioShipsSet</c>([ScenarioShips] 테이블) 대응.
/// </summary>
/// <param name="Group">그룹 번호([Group]).</param>
/// <param name="ScenarioID">시나리오 ID([ScenarioID], 조회 키).</param>
/// <param name="ShipName">선박명([ShipName]).</param>
/// <param name="ShipType">선종 문자열([ShipType]).</param>
public sealed record ScenarioShipEntity(
    int Group,
    string ScenarioID,
    string ShipName,
    string ShipType);
