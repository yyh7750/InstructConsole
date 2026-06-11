using System.Runtime.InteropServices;

namespace InstructConsole.Models.Bridge;

/// <summary>
/// BridgeIOS 등화(Light) 정보. (원본 C++ <c>ST_BIOS_LIGHT</c> 대응)
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 8)]
public struct BiosLight
{
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7, ArraySubType = UnmanagedType.Bool)]
    public bool[] IsLightNav;    // BOOL bLightNav[7]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7, ArraySubType = UnmanagedType.Bool)]
    public bool[] IsLightSig1;   // BOOL bLightSig1[7]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8, ArraySubType = UnmanagedType.Bool)]
    public bool[] IsLightSig2;   // BOOL bLightSig2[8]
}
