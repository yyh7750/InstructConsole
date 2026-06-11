using System.Runtime.InteropServices;

namespace InstructConsole.Models.Common;

/// <summary>
/// 3차원 좌표. (원본 C++ <c>PositionStruct</c> / <c>Pos3D</c> / <c>Pt3D</c> 대응)
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 8)]
public struct Position3D
{
    public double X;   // x  (Pos3D: East[m] / Pt3D: 종방향[m])
    public double Y;   // y  (Pos3D: North[m] / Pt3D: 횡방향[m])
    public double Z;   // z
}
