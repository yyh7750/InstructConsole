using System.Runtime.InteropServices;
using InstructConsole.Models.Ais;
using InstructConsole.Models.Common;
using InstructConsole.Models.Ship;
using InstructConsole.Models.Tug;

namespace InstructConsole.Models.OwnShip;

[StructLayout(LayoutKind.Sequential, Pack = 8, CharSet = CharSet.Ansi)]
public struct OwnShipData
{
    // ===== System =====
    public uint StructSize; // DWORD m_dwStructSize
    public double ToleranceRate; // double m_ToleranceRate; /* Tolerance of time step [%] */

    // ===== 시뮬레이션환경 =====
    public uint NetworkSimId; // DWORD m_dwNetworkSimId; [?]
    public int PacketId; // long m_lPacketId; [P]

    public int IOSType; // int m_nIOSType; [I]
    public ushort SimMode; // WORD m_wSimMode
    public ushort SimSpeed; // WORD m_wSimSpeed
    public ushort OutputStep; // WORD m_wOutputStep

    [MarshalAs(UnmanagedType.Bool)] public bool IsFinish; // BOOL m_bFinish
    [MarshalAs(UnmanagedType.Bool)] public bool IsRunning; // BOOL m_bRunning

    public long TimeStart; // time_t m_timeStart; /* [sec] */
    public double SimulationTime; // double m_SimulationTime; /* [sec] */
    public uint SystemTime; // DWORD m_dwSystemTime; [P]
    public double TimeStep; // double m_TimeStep; /* [sec] */
    public uint TimeStepDW; // DWORD m_dwTimeStep; [I]

    public uint HostAddress; // DWORD m_dwHostAddress; [P]

    [MarshalAs(UnmanagedType.Bool)] public bool IsTwinEngine; // BOOL m_bTwinEngine; [D]
    [MarshalAs(UnmanagedType.Bool)] public bool IsBridgeControl; // BOOL m_bBridgeControl; [I]

    // ===== Motion Solver =====
    public ushort OwnshipType; // WORD m_wOwnshipType
    public ushort EngineType; // WORD m_wEngineType
    public ushort MDevType; // WORD m_wMDevType

    public double MaxAheadRPM; // double m_MaxAheadRPM; [D]
    public double MaxAsternRPM; // double m_MaxAsternRPM; [D]

    // ===== 시나리오환경 =====
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 50)] public string SimulationID; // char m_szSimulationID[50]
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 50)] public string HarborName; // char m_szHarborName[50]
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 50)] public string ShipName; // char m_szShipName[50]
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 50)] public string CurrentFile; // char m_szCurrentFile[50]
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 50)] public string WaveFile; // char m_szWaveFile[50]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 50 * 20)] public byte[] BollardName; // char m_szBollardName[50][NO_BOLLARD]

    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)] public string VisualScene; // DBName m_szVisualScene; [D]
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)] public string SituationDisp; // DBName m_szSituationDisp; [D]
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)] public string RadarLandmass; // DBName m_szRadarLandmass; [D]
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)] public string OwnshipBow; // DBName m_szOwnshipBow; [D]

    public ushort AnchorCount; // WORD m_wAnchorCount
    public ushort TrafficCount; // WORD m_wTrafficCount; [I]
    public ushort TugCount; // WORD m_wTugCount
    public ushort NoClients; // WORD m_wNoClients
    public ushort BollardCount; // WORD m_wBollardCount

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public Position3D[] AnchorPoint; // Pt3D m_AnchorPoint[2]; [D]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = SimulationConstants.ChockCount)] public Position3D[] ChockPoint; // Pt3D m_ChockPoint[NO_CHOCK]; [D]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = SimulationConstants.BollardCount)] public Position3D[] BollardPos; // Pos3D m_BollardPos[NO_BOLLARD]

    public LatLon OriginLatLon; // LatLon m_OriginLatLon; [D]

    // ===== Environment =====
    [MarshalAs(UnmanagedType.Bool)] public bool IsInstructDepth; // BOOL m_bInstructDepth
    [MarshalAs(UnmanagedType.Bool)] public bool IsInstructWind; // BOOL m_bInstructWind
    [MarshalAs(UnmanagedType.Bool)] public bool IsInstructWave; // BOOL m_bInstructWave
    [MarshalAs(UnmanagedType.Bool)] public bool IsInstructCurrent; // BOOL m_bInstructCurrent
    [MarshalAs(UnmanagedType.Bool)] public bool IsWindNoise; // BOOL m_bWindNoise

    public double CmdWaterDepth; // double m_CmdWaterDepth; /* [m] */
    public double WaterDepth; // double m_WaterDepth; [P]

    public double CmdWindSpeed; // double m_CmdWindSpeed; /* [m/sec] */
    public double WindSpeed; // double m_WindSpeed; [P]
    public double WindRelSpeed; // double m_WindRelSpeed; [P]

    public double CmdWindDir; // double m_CmdWindDir; /* [deg] */
    public double WindDir; // double m_WindDir; [P]
    public double WindRelDir; // double m_WindRelDir; [P]

    public double CmdWaveHeight; // double m_CmdWaveHeight; /* [m] */
    public double WaveHeight; // double m_WaveHeight; [P]

    public double CmdWaveDir; // double m_CmdWaveDir; /* [deg] */
    public double WaveDirection; // double m_WaveDirection; [P]

    public double CmdCurrentSpeed; // double m_CmdCurrentSpeed; /* [m/sec] */
    public double CurrentDrift; // double m_CurrentDrift; [P]

    public double CmdCurrentDir; // double m_CmdCurrentDir; /* [deg] */
    public double CurrentSet; // double m_CurrentSet; [P]

    public double CmdCurrentHeight; // double m_CmdCurrentHeight; /* [m] */
    public double HeightTide; // double m_HeightTide; [I]

    public double MagneticVar; // double m_MagneticVar
    public double GyroHeading; // double m_GyroHeading

    public double DayTimeSecond; // double m_DayTimeSecond; [P]
    public double VisibleRange; // double m_VisibleRange; [I]
    public ushort Visibility; // WORD m_wVisibility; [I]
    public byte DayCondition; // BYTE m_byDayCondition; [I]

    public int WeatherParam; // int nWeatherParam; // Rain/Snow 1 ~ 8 level
    public int CloudParam; // int nCloudParam; // Cloud 1 ~ ?? level
    public int NightParam; // int nNightParam; // 1 ~ 4 level

    [MarshalAs(UnmanagedType.Bool)] public bool IsThunder; // BOOL m_bThunder
    [MarshalAs(UnmanagedType.Bool)] public bool IsBuzzer; // BOOL m_bBuzzer
    public int ClashSound; // int nClashSound

    // ===== Ownship Information =====
    public double OwnshipLength; // double m_OwnshipLength; [D]
    public double OwnshipBeam; // double m_OwnshipBeam; [D]
    public double OwnshipDraft; // double m_OwnshipDraft; [D]
    [MarshalAs(UnmanagedType.Bool)] public bool IsCPP; // BOOL m_bCPP

    public Position3D OwnshipPos; // Pos3D m_OwnshipPos; [P]
    public LatLon LatLon; // LatLon m_LatLon; [P]
    public LatLon GPSLatLon; // LatLon m_GPSLatLon; [P]

    public double OwnTurningRate; // double m_OwnTurningRate; [P]
    public double OwnshipHeading; // double m_OwnshipHeading; [P]
    public double OwnshipPitch; // double m_OwnshipPitch; [P]
    public double OwnshipRoll; // double m_OwnshipRoll; [P]
    public double OwnshipLatVel; // double m_OwnshipLatVel; [P]
    public double OwnshipLongVel; // double m_OwnshipLongVel; [P]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public double[] LatVel; // double m_LatVel[2]; [P]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] RudderCommand; // double m_RudderCommand[3]; [I]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] RudderValue; // double m_RudderValue[3]; [P]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] EngineCommand; // double m_EngineCommand[3]; [I]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] EngineValue; // double m_EngineValue[3]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] RPM; // double m_RPM[3]; [?]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public double[] Pitch; // double m_Pitch[2]; [?]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] BucketCommand; // double m_BucketCommand[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] BucketValue; // double m_BucketValue[3]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = SimulationConstants.ChockCount)] public MooringLine[] MooringLine; // struct MLine m_MooringLine[NO_CHOCK]

    [MarshalAs(UnmanagedType.Bool)] public bool IsPositionFlag; // BOOL m_bPositionFlag; [I]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7, ArraySubType = UnmanagedType.Bool)] public bool[] IsLightNav; // BOOL m_bLightNav[7]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7, ArraySubType = UnmanagedType.Bool)] public bool[] IsLightSig1; // BOOL m_bLightSig1[7]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8, ArraySubType = UnmanagedType.Bool)] public bool[] IsLightSig2; // BOOL m_bLightSig2[8]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 14, ArraySubType = UnmanagedType.Bool)] public bool[] IsDeckLight; // BOOL bDeckLight[14]
    [MarshalAs(UnmanagedType.Bool)] public bool LightIntensity; // BOOL cLightIntensity; /*Light 0:어두움, 1:밝음*/

    public ShipFlag ShipFlag; // struct ShipFlag m_stShipFlag
    public ShipShape ShipShape; // struct ShipShape m_stShipShape

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = SimulationConstants.SpotlightCount, ArraySubType = UnmanagedType.Bool)] public bool[] IsSpotLight; // BOOL m_bSpotLight[NO_SPOTLIGHT]; [I]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = SimulationConstants.SpotlightCount)] public double[] SpotBearing; // double m_SpotBearing[NO_SPOTLIGHT]; [I]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = SimulationConstants.SpotlightCount)] public double[] SpotElevation; // double m_SpotElevation[NO_SPOTLIGHT]; [I]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = SimulationConstants.SpotlightCount)] public double[] SpotWidth; // double m_SpotWidth[NO_SPOTLIGHT]; [I]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public Position2D[] AnchorPos; // Pos2D m_AnchorPos[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public ushort[] AnchStatus; // WORD m_wAnchStatus[2]; [?]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public double[] AnchLength; // double m_AnchLength[2]; [?]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public double[] AnchorTotalLength; // double m_AnchorTotalLength[2]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)] public bool[] IsThrusterOn; // BOOL m_bThrusterOn[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public double[] ThrustCmd; // double m_ThrustCmd[2]; [I]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public double[] ThrusterThrust; // double m_ThrusterThrust[2]; [P]

    [MarshalAs(UnmanagedType.Bool)] public bool IsOwnshipWhistle; // BOOL m_bOwnshipWhistle; [I]
    [MarshalAs(UnmanagedType.Bool)] public bool IsAccident; // BOOL m_bAccident; [P]

    // ===== Dynamic Position =====
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] DP_ThrusterCmd; // double m_dDP_ThrusterCmd[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] DP_ThrusterRpm; // double m_dDP_ThrusterRpm[3]
    [MarshalAs(UnmanagedType.Bool)] public bool IsDP_Auto_All; // BOOL m_bDP_Auto_All
    [MarshalAs(UnmanagedType.Bool)] public bool IsDP_Auto_Surge; // BOOL m_bDP_Auto_Surge
    [MarshalAs(UnmanagedType.Bool)] public bool IsDP_Auto_Sway; // BOOL m_bDP_Auto_Sway
    [MarshalAs(UnmanagedType.Bool)] public bool IsDP_Auto_Yaw; // BOOL m_bDP_Auto_Yaw
    public int Joystick_x; // int m_nJoystick_x
    public int Joystick_y; // int m_nJoystick_y
    public int Joystick_z; // int m_nJoystick_z

    public AisInfo AISInfo; // struct ST_AISINFO m_stAISInfo

    // ===== Tugboat =====
    public TugWinchCommand TugWinchCmd; // struct ST_TUG_WINCH_CMD m_stTugWinchCmd
    public TugWinchInfo TugWinchInfo; // struct ST_TUG_WINCH_INFO m_stTugWinchInfo

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)] public double[] PSAccel; // double dPSAccel[6]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)] public double[] PSVelocity; // double dPSVelocity[6]

    // ===== Fail Alarm =====
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16, ArraySubType = UnmanagedType.Bool)] public bool[] IsAlarm; // BOOL m_bAlarm[16]

    [MarshalAs(UnmanagedType.Bool)] public bool IsFailRadar; // BOOL m_bFailRadar
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailSteeringWheel; // BOOL m_bFailSteeringWheel
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailSteeringWheel2; // BOOL m_bFailSteeringWheel2
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailSteerPumpMain; // BOOL m_bFailSteerPumpMain
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailSteerPumpCenter; // BOOL m_bFailSteerPumpCenter
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailSteerPumpSub; // BOOL m_bFailSteerPumpSub
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)] public bool[] IsFailEngine; // BOOL m_bFailEngine[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)] public bool[] IsFailTurbine; // BOOL m_bFailTurbine[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)] public bool[] IsFailPitch; // BOOL m_bFailPitch[2]
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailGyroAbnormal; // BOOL m_bFailGyroAbnormal
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailGyroFail; // BOOL m_bFailGyroFail
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailGPS; // BOOL m_bFailGPS
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailLOG; // BOOL m_bFailLOG
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailECHO; // BOOL m_bFailECHO

    // ===== Engine Control =====
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public double[] PitchTransv; // double m_PitchTransv[2]; /* -100 ~ 100 */

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsDieselStart; // BOOL m_bDieselStart[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsDieselRun; // BOOL m_bDieselRun[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] DieselCmd; // double m_DieselCmd[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] DieselRPM; // double m_DieselRPM[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] DieselShaft; // double m_DieselShaft[3]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsTurbineStart; // BOOL m_bTurbineStart[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsTurbineRun; // BOOL m_bTurbineRun[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] TurbineCmd; // double m_TurbineCmd[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] TurbineRPM; // double m_TurbineRPM[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] TurbineShaft; // double m_TurbineShaft[3]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)] public bool[] IsThrusterExist; // BOOL m_bThrusterExist[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public double[] ThrusterRPM; // double m_ThrusterRPM[2]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] FuelTendency; // double m_FuelTendency[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public int[] EngineSel; // int m_iEngineSel[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public int[] ManeuverMode; // int m_iManeuverMode[3]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsClutchDiesel; // BOOL m_bClutchDiesel[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsClutchDieselAck; // BOOL m_bClutchDieselAck[3]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsClutchTurbine; // BOOL m_bClutchTurbine[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsClutchTurbineAck; // BOOL m_bClutchTurbineAck[3]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsSemiMode; // BOOL m_bSemiMode[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public byte[] SemiDieselRPM; // BYTE m_bySemiDieselRPM[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public byte[] SemiLongPitch; // BYTE m_bySemiLongPitch[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public byte[] SemiTranPitch; // BYTE m_bySemiTranPitch[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public byte[] VSPEngSpeed; // BYTE m_byVSPEngSpeed[2]

    public double MaxDieselRPM; // double m_MaxDieselRPM
    public double MaxTurbineRPM; // double m_MaxTurbineRPM

    // ===== 특수모듈 =====
    [MarshalAs(UnmanagedType.Bool)] public bool IsLanding; // BOOL m_bLanding
    [MarshalAs(UnmanagedType.Bool)] public bool IsTakeoff; // BOOL m_bTakeoff

    [MarshalAs(UnmanagedType.Bool)] public bool IsShot; // BOOL bShot; //피격
    [MarshalAs(UnmanagedType.Bool)] public bool IsSink; // BOOL bSink; //침몰
    [MarshalAs(UnmanagedType.Bool)] public bool IsLifeTube; // BOOL bLifeTube; //구명환
    [MarshalAs(UnmanagedType.Bool)] public bool IsLifeBoat; // BOOL bLifeBoat; //구명보트
    [MarshalAs(UnmanagedType.Bool)] public bool IsLifeFlare; // BOOL bLifeFlare; //LifeFlare
    [MarshalAs(UnmanagedType.Bool)] public bool IsBoatFlare; // BOOL bBoatFlare; //BoatFlare
    [MarshalAs(UnmanagedType.Bool)] public bool IsSonobuoy; // BOOL bSonobuoy; //Sonobuoy

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)] public ShipGun[] OwnShipGun; // struct ShipGun stOwnShipGun[4]
    public LynxParking LynxParking; // struct LynxParking m_stLynxParking

    public int ViewPoint; // int lViewPoint; /*뷰포인트*/
    public int ViewShipNum; // int nViewShipNum
    public int ZoomInOut; // int nZoomInOut

    // ===== ETC =====
    [MarshalAs(UnmanagedType.Bool)] public bool IsFinStabilizerOn; // BOOL m_bFinStabilizerOn
    public ushort NFUCommand; // WORD m_wNFUCommand
    public byte SteeringSel; // BYTE m_bySteeringSel

    public ushort SteeringMode; // WORD m_wSteeringMode; [I]
    public double ComdAutoCourse; // double m_ComdAutoCourse; [P]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public ushort[] ZDir; // WORD m_wZDir[2]; [?]
}
