using System.Runtime.InteropServices;

namespace InstructConsole.Models.Ship;

/// <summary>
/// Lynx 헬기 주기(Parking) 상태. (원본 C++ <c>LynxParking</c> 대응)
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 8)]
public struct LynxParking
{
    /// <summary>선박 번호.</summary>
    public int ShipNo;                                    // nShipNo

    /// <summary>주기 신호 On/Off.</summary>
    [MarshalAs(UnmanagedType.U1)] public bool IsParking;  // bParking (C++ bool, 1바이트)
}
