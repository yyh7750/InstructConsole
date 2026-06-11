namespace InstructConsole.Models.Alarm;

/// <summary>
/// 고장(알람) 주입 상태. 원본 <c>CAlarmDlg</c> 가 읽고/쓰던 InstData 의 알람·고장 플래그 묶음.
/// </summary>
public sealed record FaultState
{
    // ── 알람 (m_bAlarm[0..5]) ──
    public bool Alarm0 { get; init; }
    public bool Alarm1 { get; init; }
    public bool Alarm2 { get; init; }
    public bool Alarm3 { get; init; }
    public bool Alarm4 { get; init; }
    public bool Alarm5 { get; init; }

    // ── 추진 고장 (PORT/STBD) ──
    public bool FailDieselPort { get; init; }    // m_bFailEngine[PORT]
    public bool FailDieselStbd { get; init; }    // m_bFailEngine[STBD]
    public bool FailTurbinePort { get; init; }   // m_bFailTurbine[PORT]
    public bool FailTurbineStbd { get; init; }   // m_bFailTurbine[STBD]
    public bool FailCPPPort { get; init; }       // m_bFailPitch[PORT]
    public bool FailCPPStbd { get; init; }       // m_bFailPitch[STBD]

    // ── 조타 고장 ──
    public bool FailMainPump { get; init; }      // m_bFailSteerPumpMain
    public bool FailSubPump { get; init; }       // m_bFailSteerPumpSub
    public bool FailWheel { get; init; }         // m_bFailSteeringWheel

    // ── 항법 고장 ──
    public bool FailGyro { get; init; }          // m_bFailGyroFail
    public bool FailGyroAbnormal { get; init; }  // m_bFailGyroAbnormal
    public bool FailRadar { get; init; }         // m_bFailRadar
    public bool FailGPS { get; init; }           // m_bFailGPS
    public bool FailLOG { get; init; }           // m_bFailLOG
    public bool FailEcho { get; init; }          // m_bFailECHO
}
