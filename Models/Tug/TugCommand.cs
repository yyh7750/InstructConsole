namespace InstructConsole.Models.Tug;

/// <summary>
/// 예인선 운용 지령(교통선 배열의 한 예인선). 지정된 항목만 라이브 교통선 배열에 반영한다(null은 무시).
/// 원본 <c>CTugDlg::OnTugCommand</c>/<c>OnTurnDirection</c>/<c>OnTurnRatio</c> 가
/// <c>m_pTShip[index]</c> 의 예인 필드에 직접 기록하던 것을 대신한다.
/// </summary>
/// <param name="Index">교통선 배열의 절대 인덱스(예인선).</param>
public readonly record struct TugCommand(int Index)
{
    public TugCommandCode? Command { get; init; }   // m_wTugCommand
    public int? Position { get; init; }             // m_wTugPosition (초크 0~21)
    public bool? CWDir { get; init; }               // m_bTugCWDir (시계방향)
    public double? Thrust { get; init; }            // m_TugThrust (-100~100 [%])
    public double? Direction { get; init; }         // m_TugDirection [deg]
}
