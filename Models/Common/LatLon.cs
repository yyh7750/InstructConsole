using System.Runtime.InteropServices;

namespace InstructConsole.Models.Common;

/// <summary>
/// 위경도 좌표. (원본 C++ <c>PointStruct</c> 기반 <c>LatLon</c> 대응)
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 8)]
public struct LatLon
{
    public double Latitude;    // x  위도, +/- 90 ('-'=남위)
    public double Longitude;   // y  경도, +/- 180 ('-'=서경)
}
