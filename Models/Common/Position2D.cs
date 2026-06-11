using System.Runtime.InteropServices;

namespace InstructConsole.Models.Common;

/// <summary>
/// 2차원 좌표. (원본 C++ <c>PointStruct</c> / <c>Pos2D</c> / <c>Pt2D</c> 대응)
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 8)]
public struct Position2D
{
    public double X;   // x
    public double Y;   // y
}
