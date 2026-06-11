using System.Collections.Generic;

namespace InstructConsole.Models.Tug;

/// <summary>
/// 예인선 목표 위치(초크 위치) 이름. 원본 <c>TugDlg.cpp</c> 의 <c>g_szChockPosName[NO_CHOCK]</c>(22개) 대응.
/// 인덱스 = <see cref="TrafficShip.TugPosition"/>.
/// </summary>
public static class TugChockPositions
{
    /// <summary>NO_CHOCK = 22.</summary>
    public const int Count = 22;

    public static readonly IReadOnlyList<string> Names = new[]
    {
        "BOW",
        "Port Fore 1", "Port Fore 2", "Port Fore 3",
        "Port Mid 1", "Port Mid 2", "Port Mid 3",
        "Port Aft 1", "Port Aft 2", "Port Aft 3",
        "Port Stern",
        "Stern",
        "Stbd Stern",
        "Stbd Aft 3", "Stbd Aft 2", "Stbd Aft 1",
        "Stbd Mid 3", "Stbd Mid 2", "Stbd Mid 1",
        "Stbd Fore 3", "Stbd Fore 2", "Stbd Fore 1",
    };
}
