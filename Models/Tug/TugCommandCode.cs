namespace InstructConsole.Models.Tug;

/// <summary>
/// 예인선 운용 명령. (원본 C++ <c>commonstruct.hpp</c> 의 <c>TUG_*</c> enum 대응, 값 순서 동일)
/// <see cref="TrafficShip.TugCommand"/> 값.
/// </summary>
public enum TugCommandCode
{
    Rest = 0,      // TUG_REST (미사용)
    Start,         // TUG_START
    Quit,          // TUG_QUIT
    MoveOnTL,      // TUG_MOVEONTL (Moving on T.L.)
    Alongside,     // TUG_ALONGSIDE
    MoveToTow,     // TUG_MOVETOTOW
    MoveToTL,      // TUG_MOVETOTL
    Connect,       // TUG_CONNECT
    Disconnect,    // TUG_DISCONNECT
    Push,          // TUG_PUSH
    Pull,          // TUG_PULL
}
