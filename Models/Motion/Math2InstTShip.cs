using System.Runtime.InteropServices;
using InstructConsole.Models.Common;

namespace InstructConsole.Models.Motion;

/// <summary>
/// Math(물리) → IOS 교통선 운동 결과. (원본 C++ <c>Math2InstTShip</c> 대응)
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 8)]
public struct Math2InstTShip
{
    public double Heading;       // m_Heading
    public double Speed;         // m_Speed
    public double TurningRate;   // m_TurningRate
    public double RudderAngle;   // m_RudderAngle
    public Position3D Pos;       // PositionStruct m_Pos (x:North, y:East)
}
