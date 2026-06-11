using System.Runtime.InteropServices;

namespace InstructConsole.Models.Ship;

/// <summary>
/// 함포(Gun) 상태. (원본 C++ <c>ShipGun</c> 대응)
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 8)]
public struct ShipGun
{
    /// <summary>포신 각도 [deg].</summary>
    public double GunDeg;                                  // dGunDeg

    /// <summary>발사 여부.</summary>
    [MarshalAs(UnmanagedType.U1)] public bool IsGunShot;   // bGunShot (C++ bool, 1바이트)
}
