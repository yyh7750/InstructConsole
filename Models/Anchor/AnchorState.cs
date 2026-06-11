namespace InstructConsole.Models.Anchor;

/// <summary>
/// 앵커 현재 상태 스냅샷(좌/우현 2개). 원본 <c>CAnchorDlg</c> 가 포인터로 읽던 값들.
/// </summary>
/// <param name="Count">앵커 수(원본 m_wAnchorCount).</param>
/// <param name="Status">조작 상태 [2] (m_wAnchStatus).</param>
/// <param name="Length">체인 신출 길이 [2] (m_AnchLength).</param>
/// <param name="TotalLength">전체 체인 길이 [2] (m_AnchorTotalLength).</param>
public sealed record AnchorState(
    int Count,
    ushort[] Status,
    double[] Length,
    double[] TotalLength);
