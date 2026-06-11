using System.Runtime.InteropServices;
using InstructConsole.Models.Common;

namespace InstructConsole.Models.Motion;

/// <summary>
/// Math(물리) → IOS 예인선 운동 결과. (원본 C++ <c>Math2InstTug</c> 대응)
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 8)]
public struct Math2InstTug
{
    public double Heading;        // m_Heading
    public double Speed;          // m_Speed
    public double TurningRate;    // m_TurningRate
    public int Flag;              // m_iFlag
    public Position3D Pos;        // PositionStruct m_Pos (x:North, y:East)
    public Position3D ContactPos; // PositionStruct m_ContactPos (x:종, y:횡)
}
