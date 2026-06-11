namespace InstructConsole.Models.Anchor;

/// <summary>
/// 앵커 지령(좌/우현 1개). 지정된 항목만 라이브 <c>InstData</c> 에 반영한다(null은 무시).
/// 원본 <c>CAnchorDlg</c> 가 InstData 앵커 필드에 직접 기록하던 것을 대신한다.
/// </summary>
/// <param name="Index">앵커 인덱스(0=PORT, 1=STBD).</param>
public readonly record struct AnchorCommand(int Index)
{
    public ushort? Status { get; init; }    // m_wAnchStatus[Index] (앵커 조작 상태)
    public double? Length { get; init; }     // m_AnchLength[Index] (체인 신출 길이)
}
