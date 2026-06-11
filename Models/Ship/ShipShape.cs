using System.Runtime.InteropServices;

namespace InstructConsole.Models.Ship;

/// <summary>
/// 선박 형상물(Shape) 표시 상태. (원본 C++ <c>ShipShape</c> 대응)
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 8)]
public struct ShipShape
{
    public short One;     // nOne
    public short Two;     // nTwo
    public short Three;   // nThree
}
