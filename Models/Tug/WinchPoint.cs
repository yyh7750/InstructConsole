using System.Runtime.InteropServices;

namespace InstructConsole.Models.Tug;

/// <summary>
/// 예인선 윈치 연결점. (원본 C++ <c>ST_WINCH_POINT</c> 대응)
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 8)]
public struct WinchPoint
{
    /// <summary>걸리는 위치 (0~21).</summary>
    public int WinchPos;   // nWinchPos

    public double X;       // x
    public double Y;       // y
    public double Z;       // z
}
