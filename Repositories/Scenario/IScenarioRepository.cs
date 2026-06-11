using System.Collections.Generic;
using InstructConsole.Models.Scenario;

namespace InstructConsole.Repository.Scenario;

/// <summary>
/// 시나리오 DB([Scenario]/[ScenarioShips]) 조회. 원본 <c>CScenarioSet</c>/<c>CScenarioShipsSet</c> 대응.
/// </summary>
public interface IScenarioRepository
{
    /// <summary>전체 시나리오 ID 목록.</summary>
    IReadOnlyList<string> GetAllScenarioIds();

    /// <summary>시나리오 ID로 1건 조회(없으면 null).</summary>
    ScenarioEntity? GetById(string scenarioId);

    /// <summary>시나리오에 속한 선박 목록(원본 <c>m_strFilter="ScenarioID=?"</c>).</summary>
    IReadOnlyList<ScenarioShipEntity> GetShips(string scenarioId);
}
