using System.Runtime.InteropServices;
using InstructConsole.Models.Ais;
using InstructConsole.Models.Common;
using InstructConsole.Models.Ship;
using InstructConsole.Models.Tug;

namespace InstructConsole.Models.Traffic;

[StructLayout(LayoutKind.Sequential, Pack = 8, CharSet = CharSet.Ansi)]
public struct TrafficShip
{
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 50)] public string ShipName; // m_szShipName[50]
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 50)] public string ShipTypeName; // m_szShipType[50]

    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)] public string DBName; // m_szDBName
    public ushort ShipType; // m_wShipType

    public double Length; // m_Length
    public double Beam; // m_Beam

    public byte ControlMode; // m_byControlMode
    public Position3D TrafficPos; // m_TrafficPos
    public LatLon TShipLatLon; // m_TShipLatLon

    public double TrafficHeading; // m_TrafficHeading
    public double TrafficPitch; // m_TrafficPitch
    public double TrafficRoll; // m_TrafficRoll
    public double LatVel; // m_LatVel
    public double LongVel; // m_LongVel
    public double RudderAngle; // m_RudderAngle
    public double TurningRate; // m_TurningRate

    // ===== Trafficship 보급선 =====
    [MarshalAs(UnmanagedType.Bool)] public bool IsDispShip; // m_bDispShip
    [MarshalAs(UnmanagedType.Bool)] public bool IsPositionFlag; // m_bPositionFlag
    [MarshalAs(UnmanagedType.Bool)] public bool IsSupplyLine; // m_bSupplyLine
    [MarshalAs(UnmanagedType.Bool)] public bool IsWhistle; // m_bWhistle
    [MarshalAs(UnmanagedType.Bool)] public bool IsTowline; // m_bTowline

    // ===== Trafficship Light/Flag/ShipShape =====
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7, ArraySubType = UnmanagedType.Bool)] public bool[] IsLightNav; // m_bLightNav[7]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7, ArraySubType = UnmanagedType.Bool)] public bool[] IsLightSig1; // m_bLightSig1[7]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8, ArraySubType = UnmanagedType.Bool)] public bool[] IsLightSig2; // m_bLightSig2[8]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 14, ArraySubType = UnmanagedType.Bool)] public bool[] IsDeckLight; // bDeckLight[14]

    public ShipFlag ShipFlag; // stShipFlag
    public ShipShape ShipShape; // stShipShape

    // ===== Trafficship 예인선 =====
    public double MaxTugForce; // m_MaxTugForce
    [MarshalAs(UnmanagedType.Bool)] public bool IsTugEnable; // m_bTugEnable
    public ushort TugPosition; // m_wTugPosition
    public double TugThrust; // m_TugThrust
    public double TugDirection; // m_TugDirection
    public Position3D TowlinePoint; // m_TowlinePoint
    public ushort TugCommand; // m_wTugCommand
    public ushort TugFlag; // m_wTugFlag
    [MarshalAs(UnmanagedType.Bool)] public bool IsTugCWDir; // m_bTugCWDir

    // ===== 특수 모델(3D) =====
    [MarshalAs(UnmanagedType.Bool)] public bool IsShot; // bShot
    [MarshalAs(UnmanagedType.Bool)] public bool IsSink; // bSink
    [MarshalAs(UnmanagedType.Bool)] public bool IsLifeTube; // bLifeTube
    [MarshalAs(UnmanagedType.Bool)] public bool IsLifeBoat; // bLifeBoat
    [MarshalAs(UnmanagedType.Bool)] public bool IsLifeFlare; // bLifeFlare
    [MarshalAs(UnmanagedType.Bool)] public bool IsBoatFlare; // bBoatFlare
    [MarshalAs(UnmanagedType.Bool)] public bool IsSonobuoy; // bSonobuoy

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)] public ShipGun[] TShipGun; // stTShipGun[4]
    public LynxParking LynxParking; // m_stLynxParking

    // ===== Tugboat Simulation(Motion Solver) =====
    public ushort SimMode; // m_wSimMode
    public TugWinchInfo TugInfo; // m_stTugInfo
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)] public double[] TugForce; // m_dTugForce[6]
    public AisInfo AISInfo; // m_stAISInfo
    public WinchPoint TugWinchPoint; // m_stTugWinchPoint
}
