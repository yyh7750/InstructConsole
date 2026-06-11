using System.Runtime.InteropServices;

namespace InstructConsole.Models.Ship;

/// <summary>
/// 선박 신호기(Signal Flag) 상태. (원본 C++ <c>ShipFlag</c> 대응)
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 8)]
public struct ShipFlag
{
    public short Index;   // nIndex
    public short Mast;    // nMast
    public short One;     // nOne
    public short Two;     // nTwo
    public short Three;   // nThree
    public short Four;    // nFour
}
