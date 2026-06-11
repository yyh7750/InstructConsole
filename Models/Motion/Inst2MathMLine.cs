using System.Runtime.InteropServices;
using InstructConsole.Models.Common;

namespace InstructConsole.Models.Motion;

/// <summary>
/// IOS → Math(물리) 계류삭 명령. (원본 C++ <c>Inst2MathMLine</c> 대응)
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 8)]
public struct Inst2MathMLine
{
    public Position3D BollardPos;                          // PositionStruct m_BollardPos
    [MarshalAs(UnmanagedType.Bool)] public bool IsConnect; // BOOL m_bConnect
    public int Command;                                    // m_iCommand
    public double Tension;                                 // m_Tension
}
