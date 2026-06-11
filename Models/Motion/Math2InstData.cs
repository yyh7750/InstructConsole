using System;
using System.Runtime.InteropServices;
using InstructConsole.Models.Common;
using InstructConsole.Models.Tug;

namespace InstructConsole.Models.Motion;

/// <summary>
/// 원본 Math2InstData (Math→IOS 운동결과 패킷).
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 8, CharSet = CharSet.Ansi)]
public struct Math2InstData
{
    public uint PacketNo;   // original UINT m_uPacketNo
    public uint PacketSize;   // original UINT m_uPacketSize

    [MarshalAs(UnmanagedType.Bool)] public bool IsFinish;   // original BOOL m_bFinish
    [MarshalAs(UnmanagedType.Bool)] public bool IsCollision;   // original BOOL m_bCollision
    [MarshalAs(UnmanagedType.Bool)] public bool IsGrounding;   // original BOOL m_bGrounding

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)]
    public bool[] IsDieselRun;   // original BOOL m_bDieselRun[2]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)]
    public bool[] IsTurbineRun;   // original BOOL m_bTurbineRun[2]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)]
    public bool[] IsClutchDiesel;   // original BOOL m_bClutchDiesel[2]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)]
    public bool[] IsClutchTurbine;   // original BOOL m_bClutchTurbine[2]

    public int NoTShip;   // original int m_iNoTShip
    public int NoTug;   // original int m_iNoTug

    public Position3D Position;   // original PositionStruct m_Position (x:North, y:East)

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
    public Position2D[] AnchorPoint;   // original PointStruct m_AnchorPoint[2] (x:North, y:East)

    public double Latitude;   // original double m_Latitude
    public double Longitude;   // original double m_Longitude
    public double GPSLat;   // original double m_GPSLat
    public double GPSLon;   // original double m_GPSLon
    public double Heading;   // original double m_Heading
    public double RollAngle;   // original double m_RollAngle
    public double PitchAngle;   // original double m_PitchAngle
    public double SurgeVel;   // original double m_SurgeVel
    public double SwayVel;   // original double m_SwayVel
    public double HeaveVel;   // original double m_HeaveVel
    public double RollVel;   // original double m_RollVel
    public double PitchVel;   // original double m_PitchVel
    public double YawVel;   // original double m_YawVel

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
    public double[] RudderAngle;   // original double m_RudderAngle[2]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
    public double[] EngineVal;   // original double m_EngineVal[2]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
    public double[] RPM;   // original double m_RPM[2]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
    public double[] RPMDiesel;   // original double m_RPMDiesel[2]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
    public double[] RPMTurbine;   // original double m_RPMTurbine[2]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
    public double[] ShaftDiesel;   // original double m_ShaftDiesel[2]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
    public double[] ShaftTurbine;   // original double m_ShaftTurbine[2]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
    public double[] FuelTendency;   // original double m_FuelTendency[2]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
    public double[] Thruster;   // original double m_Thruster[2]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
    public double[] Pitch;   // original double m_Pitch[2]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
    public double[] ChainLength;   // original double m_ChainLength[2]

    public double WaterDepth;   // original double m_WaterDepth
    public double WaveHeight;   // original double m_WaveHeight
    public double WaveDir;   // original double m_WaveDir
    public double CurrentSpeed;   // original double m_CurrentSpeed
    public double CurrentDir;   // original double m_CurrentDir
    public double CurrentHeight;   // original double m_CurrentHeight
    public double WindSpeed;   // original double m_WindSpeed
    public double WindDir;   // original double m_WindDir

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
    public double[] AnchorTonF;   // original double m_AnchorTonF[2] (Anchor Tonf)

    public double UKC;   // original double m_UKC (UKC)
    public double Impact;   // original double m_dImpact (충돌 발생 시 충격량 [N-m])

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
    public double[] DP_ThrusterRpm;   // original double m_dDP_ThrusterRpm[3] (Joystick RPM, 0:x, 1:y, 2:z)

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = SimulationConstants.ChockCount)]
    public double[] WinchTensionValue;   // original double m_dWinchTensionValue[NO_CHOCK] (Mooring Tension Value)

    public TugWinchInfo OwnTugInfo;   // original ST_TUG_WINCH_INFO m_OwnTugInfo

    public IntPtr TShip;   // 원본 Math2InstTShip* m_pTShip (포인터→IntPtr)
    public IntPtr Tug;   // 원본 Math2InstTug* m_pTug (포인터→IntPtr)
}
