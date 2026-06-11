namespace InstructConsole.Models.Winch;

/// <summary>
/// 윈치(계류삭) 지령(한 초크 위치의 계류삭). 지정된 항목만 라이브 <c>InstData.MooringLine</c> 에 반영(null 무시).
/// 원본 <c>CWinchDlg</c>(OnWinchConnect/Select/Command, OnVScroll)가 <c>m_MooringLine[i]</c> 에
/// 직접 기록하던 것을 대신한다. 볼라드 좌표(BollardPos)는 엔진이 <see cref="WinchCommand"/> 와 달리
/// <c>BollardId</c> 로 InstData 의 볼라드 배열에서 직접 조회해 설정한다.
/// </summary>
/// <param name="ChockIndex">초크 인덱스(0~21).</param>
public readonly record struct WinchCommand(int ChockIndex)
{
    /// <summary>볼라드 연결 여부(m_bDisplay). true 로 연결 시 대상 타입을 볼라드로 설정한다.</summary>
    public bool? Connected { get; init; }

    public int? BollardId { get; init; }    // m_wBollardId
    public int? Command { get; init; }       // m_wCommand (계류 솔버 해석)
    public double? Tension { get; init; }    // m_Tension [tonf] (엔진은 ×1000 [N] 저장)
}
