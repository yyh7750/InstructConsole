using System.Runtime.InteropServices;
using InstructConsole.Models.Common;

namespace InstructConsole.Models.Motion;

/// <summary>
/// IOS → Math(물리) 교통선 명령. (원본 C++ <c>Inst2MathTShip</c> 대응)
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 8)]
public struct Inst2MathTShip
{
    public double Heading;     // m_Heading
    public double Speed;       // m_Speed
    public Position3D Pos;     // PositionStruct m_Pos (x:North, y:East)

    public ushort SimMode;     // WORD m_wSimMode

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
    public double[] TugForce;  // m_dTugForce[6]
}
