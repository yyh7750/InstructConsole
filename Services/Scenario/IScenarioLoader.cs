using System.Collections.Generic;

namespace InstructConsole.Services.Scenario;

/// <summary>
/// 시나리오를 DB에서 읽어 시뮬레이션 엔진에 적용한다. 원본 <c>CInitializeDlg</c>/<c>CControlDlg::SetScenarioData</c> 의
/// "시나리오 → InstData(환경/교통선)" 흐름 대응.
/// </summary>
public interface IScenarioLoader
{
    /// <summary>선택 가능한 시나리오 ID 목록.</summary>
    IReadOnlyList<string> GetScenarioIds();

    /// <summary>
    /// 시나리오를 엔진에 적용한다(환경 설정 + 교통선 배치). 존재하지 않으면 false.
    /// </summary>
    bool Load(string scenarioId);
}
