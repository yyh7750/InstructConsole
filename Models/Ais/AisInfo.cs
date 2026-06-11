using System.Runtime.InteropServices;

namespace InstructConsole.Models.Ais;

/// <summary>
/// AIS(선박 자동 식별 장치) 정보. (원본 C++ <c>ST_AISINFO</c> 대응)
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 8, CharSet = CharSet.Ansi)]
public struct AisInfo
{
    /// <summary>목적지.</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 20)]
    public string Destination;                          // char m_szDestination[20]

    /// <summary>MMSI 번호.</summary>
    public int MMSI;                                    // int m_nMMSI

    /// <summary>IMO 번호.</summary>
    public int IMONo;                                   // int m_nIMONo

    /// <summary>호출 부호.</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 7)]
    public string CallSign;                             // char m_szCallSign[7]

    /// <summary>선종.</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 20)]
    public string ShipType;                             // char m_szShipType[20]

    /// <summary>흘수(Draft).</summary>
    public int Draft;                                   // int m_nDraft

    [MarshalAs(UnmanagedType.Bool)] public bool IsEnable;   // BOOL m_bEnable
}
