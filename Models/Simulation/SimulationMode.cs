namespace InstructConsole.Models.Simulation;

/// <summary>
/// 시뮬레이션 모드. (원본 C++ commonstruct.hpp 의 <c>MODE_*</c> enum 대응, 값 순서 동일)
/// </summary>
public enum SimulationMode
{
    Regular = 0,    // MODE_REGULAR
    Replay,         // MODE_REPLAY
    Client,         // MODE_CLIENT
    Server,         // MODE_SERVER
    Maneuver,       // MODE_MANEUVER
    Restart,        // MODE_RESTART
    TugClient,      // MODE_TUG_CLIENT
    Dp,             // MODE_DP (Dynamic Position)
}
