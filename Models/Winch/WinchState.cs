using System.Collections.Generic;

namespace InstructConsole.Models.Winch;

/// <summary>
/// 윈치(계류) 현재 상태(스레드 안전 복사본). 다이얼로그 열 때 읽어와 표시값을 맞춘다.
/// 원본 <c>CWinchDlg</c> 가 포인터로 라이브 계류삭/볼라드를 읽던 것을 대신한다.
/// </summary>
/// <param name="BollardNames">볼라드 이름 목록(콤보 소스).</param>
/// <param name="BrkLoad">현재 파단하중.</param>
/// <param name="InitBrkLoad">초기 파단하중(설정 하한 기준).</param>
/// <param name="Lines">초크별 계류삭 상태(길이 22).</param>
public sealed record WinchState(
    IReadOnlyList<string> BollardNames,
    double BrkLoad,
    double InitBrkLoad,
    IReadOnlyList<WinchLineState> Lines);

/// <summary>초크 한 곳의 계류삭 상태.</summary>
/// <param name="Connected">연결됨(m_bDisplay).</param>
/// <param name="CanConnect">연결 토글 가능(대상 타입이 볼라드일 때).</param>
/// <param name="BollardId">연결 볼라드 인덱스.</param>
/// <param name="Command">윈치 명령 코드.</param>
/// <param name="Tension">장력 [tonf].</param>
public sealed record WinchLineState(
    bool Connected,
    bool CanConnect,
    int BollardId,
    int Command,
    double Tension);
