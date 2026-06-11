namespace InstructConsole.Models.Light;

/// <summary>
/// 자선 등화 현재 상태(스레드 안전 복사본). 다이얼로그 열 때 읽어와 표시값을 맞춘다.
/// 원본 <c>CLightDlg::DoDataExchange</c> 가 포인터로 라이브 배열을 읽던 것을 대신한다.
/// </summary>
/// <param name="Nav">항해등 (길이 7).</param>
/// <param name="Sig1">신호등 1 (길이 7).</param>
/// <param name="Sig2">신호등 2 (길이 8).</param>
/// <param name="Whistle">기적 (m_bOwnshipWhistle).</param>
public sealed record LightState(bool[] Nav, bool[] Sig1, bool[] Sig2, bool Whistle);
