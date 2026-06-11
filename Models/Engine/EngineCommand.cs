namespace InstructConsole.Models.Engine;

/// <summary>
/// 자선 엔진 지령(한쪽: PORT=0/STBD=1). 지정된 항목만 라이브 <c>InstData</c> 에 반영한다(null은 무시).
/// 원본 <c>CEngineDlg::OnEngineCommand</c> 가 InstData 의 엔진 배열에 직접 기록하던 것을 대신한다.
/// </summary>
/// <param name="Index">엔진 인덱스(0=PORT, 1=STBD).</param>
public readonly record struct EngineCommand(int Index)
{
    /// <summary>디젤 클러치 연결 여부(true=연결). 엔진은 CONNECT=0/DISCONNECT=1 로 인코딩.</summary>
    public bool? ClutchDieselConnect { get; init; }     // m_bClutchDiesel

    /// <summary>터빈 클러치 연결 여부(true=연결).</summary>
    public bool? ClutchTurbineConnect { get; init; }    // m_bClutchTurbine

    /// <summary>엔진 선택(ENG_DIESEL/ENG_TURBINE).</summary>
    public int? EngineSel { get; init; }                // m_iEngineSel

    public bool? StartDiesel { get; init; }             // m_bDieselStart
    public bool? StartTurbine { get; init; }            // m_bTurbineStart
    public bool? SemiMode { get; init; }                // m_bSemiMode
    public int? ManeuverMode { get; init; }             // m_iManeuverMode (MMODE_*)
    public byte? SemiDieselRPM { get; init; }           // m_bySemiDieselRPM
    public byte? SemiLongPitch { get; init; }           // m_bySemiLongPitch
    public byte? SemiTranPitch { get; init; }           // m_bySemiTranPitch
    public byte? VSPEngSpeed { get; init; }             // m_byVSPEngSpeed (MHC RPM 선택)
    public double? DieselCommand { get; init; }         // m_DieselCmd [RPM]
    public double? TurbineCommand { get; init; }        // m_TurbineCmd [RPM]
}
