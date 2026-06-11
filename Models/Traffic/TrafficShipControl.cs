using System.Runtime.InteropServices;
using InstructConsole.Models.Common;

namespace InstructConsole.Models.Traffic;

/// <summary>
/// 교통선 제어 명령. (원본 C++ <c>TShipControl</c> 대응)
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 8, CharSet = CharSet.Ansi)]
public struct TrafficShipControl
{
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 50)]
    public string STRScenarioID;                              // m_STRScenarioID[50]

    public ushort SimMode;                                    // m_wSimMode

    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 50)]
    public string HarborName;                                 // m_szHarborName[50]

    public int TrafficID;                                     // m_iTrafficID
    public Position3D NewPos;                                 // m_NewPos
    public double NewHeading;                                 // m_NewHeading
    public double NewSpeed;                                   // m_NewSpeed

    /// <summary>TRUE=New Position, FALSE=New Course.</summary>
    [MarshalAs(UnmanagedType.Bool)] public bool IsNewPosition; // BOOL m_bNewPosition

    [MarshalAs(UnmanagedType.Bool)] public bool IsNeedUpdate;  // BOOL m_bNeedUpdate
}
