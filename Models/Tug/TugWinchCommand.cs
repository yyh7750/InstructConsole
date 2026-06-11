using System.Runtime.InteropServices;

namespace InstructConsole.Models.Tug;

/// <summary>
/// 예인선 윈치 명령. (원본 C++ <c>ST_TUG_WINCH_CMD</c> 대응)
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 8)]
public struct TugWinchCommand
{
    /// <summary>구동 시작 (OFF/ON).</summary>
    [MarshalAs(UnmanagedType.Bool)] public bool IsRunningStart;  // BOOL bRunningStart

    /// <summary>소스 (OFF/ON).</summary>
    [MarshalAs(UnmanagedType.Bool)] public bool IsSource;        // BOOL bSource

    /// <summary>속도 (LOW/HIGH).</summary>
    public int Speed;                                            // nSpeed

    /// <summary>브레이크 (Close/Open/Auto).</summary>
    public int Brake;                                            // nBrake

    /// <summary>레버 (NEUTRAL/PAY OUT/HAUL-IN).</summary>
    public int Lever;                                            // nLever

    /// <summary>초크 위치 (0~21). -1 이면 윈치 연결 안됨.</summary>
    public int ChockPos;                                         // nChockPos
}
