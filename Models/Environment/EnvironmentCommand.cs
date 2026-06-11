namespace InstructConsole.Models.Environment;

/// <summary>
/// 환경(파랑/바람/조류) 설정 지령. 지정된 항목만 라이브 <c>InstData</c> 의 Cmd 필드에 반영한다(null은 무시).
/// 원본 <c>CWaveDlg</c>/<c>CWindDlg</c>/<c>CCurrentDlg</c> 가 InstData 환경 명령 필드에 직접 기록하던 것을 대신한다.
/// </summary>
public readonly record struct EnvironmentCommand
{
    // ── 파랑(Wave) ──
    public double? WaveHeight { get; init; }       // m_CmdWaveHeight [m]
    public double? WaveDir { get; init; }          // m_CmdWaveDir [deg]
    public bool? InstructWave { get; init; }       // m_bInstructWave

    // ── 바람(Wind) ──
    public double? WindSpeed { get; init; }        // m_CmdWindSpeed [m/sec]
    public double? WindDir { get; init; }          // m_CmdWindDir [deg]
    public bool? InstructWind { get; init; }       // m_bInstructWind
    public bool? WindNoise { get; init; }          // m_bWindNoise

    // ── 조류(Current) ──
    public double? CurrentSpeed { get; init; }     // m_CmdCurrentSpeed [m/sec]
    public double? CurrentDir { get; init; }       // m_CmdCurrentDir [deg]
    public double? CurrentHeight { get; init; }    // m_CmdCurrentHeight [m]
    public bool? InstructCurrent { get; init; }    // m_bInstructCurrent

    // ── 수심(Depth) ──
    public double? WaterDepth { get; init; }       // m_CmdWaterDepth [m]
    public bool? InstructDepth { get; init; }      // m_bInstructDepth
}
