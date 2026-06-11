namespace InstructConsole.Models.Simulation;

/// <summary>
/// Instructor 엔진의 실행 상태(WPF 측 상태 머신).
/// 원본의 m_bRunning/m_bFinish/m_bInitSystem 플래그 조합을 명시적 상태로 모델링.
/// </summary>
public enum SimulationStatus
{
    /// <summary>초기화 전.</summary>
    Idle,

    /// <summary>Initialize 직후, 첫 틱의 InitSystem(Datum/Motion/Network) 대기/수행 중.</summary>
    Initializing,

    /// <summary>매 틱 Run() 수행 중.</summary>
    Running,

    /// <summary>일시 정지.</summary>
    Paused,

    /// <summary>종료됨.</summary>
    Finished,
}
