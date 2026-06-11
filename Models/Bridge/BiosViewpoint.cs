using System.Runtime.InteropServices;

namespace InstructConsole.Models.Bridge;

/// <summary>
/// BridgeIOS 시점(Viewpoint) 정보. (원본 C++ <c>ST_BIOS_VIEWPOINT</c> 대응)
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 8)]
public struct BiosViewpoint
{
    public int Viewpoint;     // nViewpoint
    public int ViewShipNum;   // nViewShipNum
    public int ZoomInOut;     // nZoomInOut
}
