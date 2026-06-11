using System.Runtime.InteropServices;

namespace InstructConsole.Models.Bridge;

/// <summary>
/// BridgeIOS 앵커(Anchor) 정보. (원본 C++ <c>ST_BIOS_ANCHOR</c> 대응)
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 8)]
public struct BiosAnchor
{
    /// <summary>0:PORT, 1:STBD. 값 0:STOWED, 1:RELEASE, 2:LOCK, 3:WINCH.</summary>
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
    public ushort[] AnchorStatus;   // WORD wAnchorStatus[2]
}
