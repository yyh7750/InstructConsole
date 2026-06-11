using System.Runtime.InteropServices;
using InstructConsole.Models.Common;
using InstructConsole.Models.Ship;

namespace InstructConsole.Models.Traffic;

[StructLayout(LayoutKind.Sequential, Pack = 8, CharSet = CharSet.Ansi)]
public struct StrTrafficShip
{
    // ===== Identity =====
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)] public string ShipName;        // m_szShipName
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)] public string ShipTypeSZ;    // m_szShipType
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)] public string DBName;          // m_szDBName
    public ushort ShipType;                        // m_wShipType
    public byte ControlMode;                       // m_byControlMode

    // ===== Geometry & Pose =====
    public Position3D TrafficPos;                  // m_TrafficPos
    public double Length;                          // m_Length
    public double Beam;                            // m_Beam
    public double TrafficHeading;                  // m_TrafficHeading
    public double TrafficPitch;                    // m_TrafficPitch
    public double TrafficRoll;                     // m_TrafficRoll

    // ===== Display Flags =====
    [MarshalAs(UnmanagedType.Bool)] public bool IsDispShip;                        // m_bDispShip
    [MarshalAs(UnmanagedType.Bool)] public bool IsPositionFlag;                    // m_bPositionFlag
    [MarshalAs(UnmanagedType.Bool)] public bool IsSupplyLine;                      // m_bSupplyLine
    [MarshalAs(UnmanagedType.Bool)] public bool IsWhistle;                         // m_bWhistle
    [MarshalAs(UnmanagedType.Bool)] public bool IsTowline;                         // m_bTowline
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7, ArraySubType = UnmanagedType.Bool)] public bool[] IsLightNav;       // m_bLightNav
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7, ArraySubType = UnmanagedType.Bool)] public bool[] IsLightSig1;      // m_bLightSig1
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8, ArraySubType = UnmanagedType.Bool)] public bool[] IsLightSig2;      // m_bLightSig2

    // ===== Velocity & Tug =====
    public double LatVel;                          // m_LatVel
    public double LongVel;                         // m_LongVel
    public double MaxTugForce;                     // m_MaxTugForce
    [MarshalAs(UnmanagedType.Bool)] public bool IsTugEnable;                       // m_bTugEnable
    public ushort TugPosition;                     // m_wTugPosition
    public double TugThrust;                       // m_TugThrust
    public double TugDirection;                    // m_TugDirection
    public Position3D TowlinePoint;                // m_TowlinePoint

    // ===== Tug Control & Steering =====
    public ushort TugCommand;                      // m_wTugCommand
    public ushort TugFlag;                         // m_wTugFlag
    [MarshalAs(UnmanagedType.Bool)] public bool IsTugCWDir;                        // m_bTugCWDir
    public double RudderAngle;                     // m_RudderAngle
    public double TurningRate;                     // m_TurningRate

    // ===== Composite State =====
    public ShipFlag ShipFlag;             // stShipFlag
    public ShipShape ShipShape;           // stShipShape

    // ===== Damage & Survival =====
    [MarshalAs(UnmanagedType.Bool)] public bool IsShot;                            // bShot
    [MarshalAs(UnmanagedType.Bool)] public bool IsSink;                            // bSink
    [MarshalAs(UnmanagedType.Bool)] public bool IsLifeTube;                        // bLifeTube
    [MarshalAs(UnmanagedType.Bool)] public bool IsLifeBoat;                        // bLifeBoat
    [MarshalAs(UnmanagedType.Bool)] public bool IsLifeFlare;                       // bLifeFlare
    [MarshalAs(UnmanagedType.Bool)] public bool IsBoatFlare;                       // bBoatFlare
    [MarshalAs(UnmanagedType.Bool)] public bool IsSonobuoy;                        // bSonobuoy
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 14, ArraySubType = UnmanagedType.Bool)] public bool[] IsDeckLight;     // bDeckLight

    // ===== Armament & Parking =====
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)] public ShipGun[] TShipGun;   // stTShipGun
    public LynxParking LynxParking;       // m_stLynxParking

    // ===== Position (Geo) =====
    public LatLon TShipLatLon;                     // m_TShipLatLon
}
