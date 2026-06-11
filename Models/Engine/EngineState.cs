namespace InstructConsole.Models.Engine;

/// <summary>
/// 자선 엔진 현재 상태(스레드 안전 복사본). 다이얼로그 열 때 읽어와 표시값/가용성을 맞춘다.
/// 원본 <c>CEngineDlg::InitValue</c>/<c>UpdateState</c> 가 포인터로 라이브 값을 읽던 것을 대신한다.
/// </summary>
/// <param name="IsTwinEngine">쌍축 여부(STBD 활성 조건).</param>
/// <param name="EngineType">엔진 종류(ENG_*).</param>
/// <param name="MDevType">추진/조타 장치(MDEV_*).</param>
/// <param name="OwnshipType">자선 종류(OWNSHIP_*).</param>
public sealed record EngineState(
    bool IsTwinEngine,
    int EngineType,
    int MDevType,
    int OwnshipType,
    EngineSideState Port,
    EngineSideState Stbd);

/// <summary>엔진 한쪽(PORT/STBD)의 상태.</summary>
public sealed record EngineSideState(
    bool ClutchDieselConnected,
    bool ClutchTurbineConnected,
    bool ConnectedDiesel,
    bool ConnectedTurbine,
    bool StartDiesel,
    bool StartTurbine,
    bool RunDiesel,
    bool RunTurbine,
    bool SemiMode,
    int ManeuverMode,
    byte SemiDieselRPM,
    byte SemiLongPitch,
    byte SemiTranPitch,
    byte VSPEngSpeed,
    double DieselShaft,
    double TurbineShaft,
    double DieselRPM,
    double TurbineRPM,
    double DieselCommand,
    double TurbineCommand);
