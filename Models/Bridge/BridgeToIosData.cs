using System.Runtime.InteropServices;

namespace InstructConsole.Models.Bridge;

/// <summary>
/// BridgeIOS → IOS 수신 데이터. (원본 C++ <c>ST_BIOS_TO_IOS_DATA</c> 대응)
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 8)]
public struct BridgeToIosData
{
    /// <summary>제어 모드. 0:IOS, 1:Bridge.</summary>
    [MarshalAs(UnmanagedType.Bool)] public bool IsControlMode;   // BOOL bControlMode

    public BiosViewpoint Viewpoint;   // stViewpoint
    public BiosLight Light;           // stLight
    public BiosAnchor Anchor;         // stAnchor
}
