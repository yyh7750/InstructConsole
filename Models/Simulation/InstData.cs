using System;
using System.Runtime.InteropServices;
using InstructConsole.Models.Ais;
using InstructConsole.Models.Common;
using InstructConsole.Models.Ship;
using InstructConsole.Models.Traffic;
using InstructConsole.Models.Tug;

namespace InstructConsole.Models.Simulation;

[StructLayout(LayoutKind.Sequential, Pack = 8, CharSet = CharSet.Ansi)]
public struct InstData
{
    // ===== System =====
    public uint StructSize;                                       // DWORD m_dwStructSize;
    public double ToleranceRate;                                  // double m_ToleranceRate; Tolerance of time step [%]

    // ===== 시뮬레이션환경 =====
    public uint NetworkSimId;                                     // DWORD m_dwNetworkSimId; [?] Network Simulation ID
    public int PacketId;                                          // long m_lPacketId; [P] Packet ID / Elapsed Running Time

    public int IOSType;                                           // int m_nIOSType; [I] Kind of IOS
    public ushort SimMode;                                        // WORD m_wSimMode;
    public ushort SimSpeed;                                       // WORD m_wSimSpeed;
    public ushort OutputStep;                                     // WORD m_wOutputStep;

    [MarshalAs(UnmanagedType.Bool)] public bool IsFinish;                                         // BOOL m_bFinish;
    [MarshalAs(UnmanagedType.Bool)] public bool IsRunning;                                        // BOOL m_bRunning;

    public long TimeStart;                                        // time_t m_timeStart; Simulation start time [sec]
    public double SimulationTime;                                 // double m_SimulationTime; Current simulation time [sec]
    public uint SystemTime;                                       // DWORD m_dwSystemTime; [P] System time, seconds from midnight
    public double TimeStep;                                       // double m_TimeStep; Simulation time step [sec]
    public uint TimeStepDW;                                     // DWORD m_dwTimeStep; [I] Size of Simulation Time Step

    public uint HostAddress;                                      // DWORD m_dwHostAddress; [P] Internet address of simulation host

    [MarshalAs(UnmanagedType.Bool)] public bool IsTwinEngine;                                     // BOOL m_bTwinEngine; [D] Single engine = FALSE, Twin engine = TRUE
    [MarshalAs(UnmanagedType.Bool)] public bool IsBridgeControl;                                  // BOOL m_bBridgeControl; [I] Initial bridge control mode

    // ===== Motion Solver =====
    public ushort OwnshipType;                                    // WORD m_wOwnshipType; Values for ownship type
    public ushort EngineType;                                     // WORD m_wEngineType; Engine 종류
    public ushort MDevType;                                       // WORD m_wMDevType; 추진 및 조타 장치 종류

    public double MaxAheadRPM;                                    // double m_MaxAheadRPM; [D] Maximum ahead rpm for selected ship
    public double MaxAsternRPM;                                   // double m_MaxAsternRPM; [D] Maximum astern rpm for selected ship

    // ===== 시나리오환경 =====
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 50)] public string SimulationID;                   // char m_szSimulationID[50];
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 50)] public string HarborName;                     // char m_szHarborName[50];
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 50)] public string ShipName;                       // char m_szShipName[50];
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 50)] public string CurrentFile;                    // char m_szCurrentFile[50];
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 50)] public string WaveFile;                       // char m_szWaveFile[50];
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 50 * 20)] public byte[] BollardName;                // char m_szBollardName[50][NO_BOLLARD];

    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)] public string VisualScene;                    // DBName m_szVisualScene; [D] Visual Scene Database Name
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)] public string SituationDisp;                  // DBName m_szSituationDisp; [D] Visual Situation Display Database Name
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)] public string RadarLandmass;                  // DBName m_szRadarLandmass; [D] Radar Landmass Database Name
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)] public string OwnshipBow;                     // DBName m_szOwnshipBow; [D] Ownship Bow Database Name

    public ushort AnchorCount;                                    // WORD m_wAnchorCount;
    public ushort TrafficCount;                                   // WORD m_wTrafficCount; [I] Traffic ship count
    public ushort TugCount;                                       // WORD m_wTugCount;
    public ushort NoClients;                                      // WORD m_wNoClients;
    public ushort BollardCount;                                   // WORD m_wBollardCount;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public Position3D[] AnchorPoint;          // Pt3D m_AnchorPoint[2]; [D] Anchor position
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = SimulationConstants.ChockCount)] public Position3D[] ChockPoint; // Pt3D m_ChockPoint[NO_CHOCK]; [D] Chock coordinate
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = SimulationConstants.BollardCount)] public Position3D[] BollardPos; // Pos3D m_BollardPos[NO_BOLLARD];

    public LatLon OriginLatLon;                          // LatLon m_OriginLatLon; [D] Origin Latitude & Longitude [deg]

    // ===== Environment =====
    [MarshalAs(UnmanagedType.Bool)] public bool IsInstructDepth;                                  // BOOL m_bInstructDepth;
    [MarshalAs(UnmanagedType.Bool)] public bool IsInstructWind;                                   // BOOL m_bInstructWind;
    [MarshalAs(UnmanagedType.Bool)] public bool IsInstructWave;                                   // BOOL m_bInstructWave;
    [MarshalAs(UnmanagedType.Bool)] public bool IsInstructCurrent;                                // BOOL m_bInstructCurrent;
    [MarshalAs(UnmanagedType.Bool)] public bool IsWindNoise;                                      // BOOL m_bWindNoise;

    public double CmdWaterDepth;                                  // double m_CmdWaterDepth; Command water depth [m]
    public double WaterDepth;                                     // double m_WaterDepth; [P] Water depth [m]

    public double CmdWindSpeed;                                   // double m_CmdWindSpeed; Command wind speed [m/sec]
    public double WindSpeed;                                      // double m_WindSpeed; [P] True Wind Speed [m/sec]
    public double WindRelSpeed;                                   // double m_WindRelSpeed; [P] Relative Wind Speed [m/sec]

    public double CmdWindDir;                                     // double m_CmdWindDir; Command wind direction [deg]
    public double WindDir;                                        // double m_WindDir; [P] True Wind Direction [deg]
    public double WindRelDir;                                     // double m_WindRelDir; [P] Relative Wind Direction [deg]

    public double CmdWaveHeight;                                  // double m_CmdWaveHeight; Command wave height [m]
    public double WaveHeight;                                     // double m_WaveHeight; [P] Wave Height [m]

    public double CmdWaveDir;                                     // double m_CmdWaveDir; Command wave direction [deg]
    public double WaveDirection;                                  // double m_WaveDirection; [P] Wave Direction Angle [deg]

    public double CmdCurrentSpeed;                                // double m_CmdCurrentSpeed; Command current speed [m/sec]
    public double CurrentDrift;                                   // double m_CurrentDrift; [P] True Current Drift [m/sec]

    public double CmdCurrentDir;                                  // double m_CmdCurrentDir; Command current direction [deg]
    public double CurrentSet;                                     // double m_CurrentSet; [P] True Current Set [deg]

    public double CmdCurrentHeight;                               // double m_CmdCurrentHeight; Command current height [m]
    public double HeightTide;                                     // double m_HeightTide; [I] Height of tide [m]

    public double MagneticVar;                                    // double m_MagneticVar; Magnetic variation
    public double GyroHeading;                                    // double m_GyroHeading;

    public double DayTimeSecond;                                  // double m_DayTimeSecond; [P] Time of Day, Seconds from Midnight
    public double VisibleRange;                                   // double m_VisibleRange; [I] Range of Visibility [m]
    public ushort Visibility;                                     // WORD m_wVisibility; [I] Visibility, 0=No Change
    public byte DayCondition;                                     // BYTE m_byDayCondition; [I] Day Condition

    public int WeatherParam;                                      // int nWeatherParam; Rain/Snow 1 ~ 8 level
    public int CloudParam;                                        // int nCloudParam; Cloud 1 ~ ?? level
    public int NightParam;                                        // int nNightParam; 야간 1 ~ 4 level

    [MarshalAs(UnmanagedType.Bool)] public bool IsThunder;                                        // BOOL m_bThunder;
    [MarshalAs(UnmanagedType.Bool)] public bool IsBuzzer;                                         // BOOL m_bBuzzer;
    public int ClashSound;                                        // int nClashSound; 자선 충돌음 관련 플래그

    // ===== Ownship Information =====
    public double OwnshipLength;                                  // double m_OwnshipLength; [D] Ownship Length [m]
    public double OwnshipBeam;                                    // double m_OwnshipBeam; [D] Ownship Beam [m]
    public double OwnshipDraft;                                   // double m_OwnshipDraft; [D] Ownship draft [m]
    [MarshalAs(UnmanagedType.Bool)] public bool IsCPP;                                            // BOOL m_bCPP;

    public Position3D OwnshipPos;                        // Pos3D m_OwnshipPos; [P] Ownship Position [m]
    public LatLon LatLon;                                // LatLon m_LatLon; [P] Latitude & Longitude [deg]
    public LatLon GPSLatLon;                             // LatLon m_GPSLatLon; [P] GPS Latitude & Longitude [deg]

    public double OwnTurningRate;                                 // double m_OwnTurningRate; [P] Ownship turning rate [deg/sec]
    public double OwnshipHeading;                                 // double m_OwnshipHeading; [P] Ownship Heading Angle [deg]
    public double OwnshipPitch;                                   // double m_OwnshipPitch; [P] Ownship Pitch Angle [deg]
    public double OwnshipRoll;                                    // double m_OwnshipRoll; [P] Ownship Roll Angle [deg]
    public double OwnshipLatVel;                                  // double m_OwnshipLatVel; [P] Ownship lateral vel. [m/sec]
    public double OwnshipLongVel;                                 // double m_OwnshipLongVel; [P] Ownship longitudinal vel. [m/sec]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public double[] LatVel;                      // double m_LatVel[2]; [P] Lateral velocity, [0]-Bow, [1]-Stern

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] RudderCommand;               // double m_RudderCommand[3]; [I] Rudder angle command [deg]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] RudderValue;                 // double m_RudderValue[3]; [P] Ownship rudder angle [deg]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] EngineCommand;               // double m_EngineCommand[3]; [I] -1 to 1
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] EngineValue;                 // double m_EngineValue[3];

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] RPM;                         // double m_RPM[3]; [?] Ownship 축 회전수
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public double[] Pitch;                       // double m_Pitch[2]; [?] Ownship Pitch (-100 to 100)

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] BucketCommand;               // double m_BucketCommand[3]; -1.0 ~ 1.0
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] BucketValue;                 // double m_BucketValue[3];

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = SimulationConstants.ChockCount)] public MooringLine[] MooringLine; // struct MLine m_MooringLine[NO_CHOCK];

    [MarshalAs(UnmanagedType.Bool)] public bool IsPositionFlag;                                   // BOOL m_bPositionFlag; [I] Ownship Position, FALSE=Normal TRUE=Reposition
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7, ArraySubType = UnmanagedType.Bool)] public bool[] IsLightNav;                      // BOOL m_bLightNav[7];
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7, ArraySubType = UnmanagedType.Bool)] public bool[] IsLightSig1;                     // BOOL m_bLightSig1[7];
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8, ArraySubType = UnmanagedType.Bool)] public bool[] IsLightSig2;                     // BOOL m_bLightSig2[8];
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 14, ArraySubType = UnmanagedType.Bool)] public bool[] IsDeckLight;                    // BOOL bDeckLight[14];
    [MarshalAs(UnmanagedType.Bool)] public bool LightIntensity;                                   // BOOL cLightIntensity; Light 0:어두움, 1:밝음

    public ShipFlag ShipFlag;                            // struct ShipFlag m_stShipFlag;
    public ShipShape ShipShape;                          // struct ShipShape m_stShipShape;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = SimulationConstants.SpotlightCount, ArraySubType = UnmanagedType.Bool)] public bool[] IsSpotLight; // BOOL m_bSpotLight[NO_SPOTLIGHT]; [I] Spot Light 1~2
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = SimulationConstants.SpotlightCount)] public double[] SpotBearing; // double m_SpotBearing[NO_SPOTLIGHT]; [I] Spot Light bearing
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = SimulationConstants.SpotlightCount)] public double[] SpotElevation; // double m_SpotElevation[NO_SPOTLIGHT]; [I] Spot Light Elevation Angle
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = SimulationConstants.SpotlightCount)] public double[] SpotWidth; // double m_SpotWidth[NO_SPOTLIGHT]; [I] Spot Light Width Angle

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public Position2D[] AnchorPos;            // Pos2D m_AnchorPos[2]; Anchor coordinate, [0]-Port, [1]-Stbd [m]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public ushort[] AnchStatus;                  // WORD m_wAnchStatus[2]; [?] Anchor status
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public double[] AnchLength;                  // double m_AnchLength[2]; [?] Anchor chain out length
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public double[] AnchorTotalLength;           // double m_AnchorTotalLength[2];

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)] public bool[] IsThrusterOn;                    // BOOL m_bThrusterOn[2];
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public double[] ThrustCmd;                   // double m_ThrustCmd[2]; [I] Thruster command thrust -1 to 1
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public double[] ThrusterThrust;              // double m_ThrusterThrust[2]; [P] Thruster thrust -1 to 1

    [MarshalAs(UnmanagedType.Bool)] public bool IsOwnshipWhistle;                                 // BOOL m_bOwnshipWhistle; [I] Ownship whistle
    [MarshalAs(UnmanagedType.Bool)] public bool IsAccident;                                       // BOOL m_bAccident; [P] Collision or Grounding

    // ===== Dynamic Position =====
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] DP_ThrusterCmd;              // double m_dDP_ThrusterCmd[3]; DPS -> IOS -> MotionSlover
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] DP_ThrusterRpm;              // double m_dDP_ThrusterRpm[3]; MotionSlover -> IOS -> DPS
    [MarshalAs(UnmanagedType.Bool)] public bool IsDP_Auto_All;                                    // BOOL m_bDP_Auto_All;
    [MarshalAs(UnmanagedType.Bool)] public bool IsDP_Auto_Surge;                                  // BOOL m_bDP_Auto_Surge;
    [MarshalAs(UnmanagedType.Bool)] public bool IsDP_Auto_Sway;                                   // BOOL m_bDP_Auto_Sway;
    [MarshalAs(UnmanagedType.Bool)] public bool IsDP_Auto_Yaw;                                    // BOOL m_bDP_Auto_Yaw;
    public int Joystick_x;                                        // int m_nJoystick_x;
    public int Joystick_y;                                        // int m_nJoystick_y;
    public int Joystick_z;                                        // int m_nJoystick_z;

    public AisInfo AISInfo;                              // struct ST_AISINFO m_stAISInfo;

    // ===== Tugboat =====
    public TugWinchCommand TugWinchCmd;                  // struct ST_TUG_WINCH_CMD m_stTugWinchCmd;
    public TugWinchInfo TugWinchInfo;                    // struct ST_TUG_WINCH_INFO m_stTugWinchInfo;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)] public double[] PSAccel;                     // double dPSAccel[6]; 의예인선의 가속도(PS Proper seamanship)
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)] public double[] PSVelocity;                  // double dPSVelocity[6]; 의예인선의 속도(PS Proper seamanship)

    // ===== Fail Alarm =====
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16, ArraySubType = UnmanagedType.Bool)] public bool[] IsAlarm;                        // BOOL m_bAlarm[16];

    [MarshalAs(UnmanagedType.Bool)] public bool IsFailRadar;                                      // BOOL m_bFailRadar;
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailSteeringWheel;                              // BOOL m_bFailSteeringWheel;
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailSteeringWheel2;                             // BOOL m_bFailSteeringWheel2;
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailSteerPumpMain;                              // BOOL m_bFailSteerPumpMain;
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailSteerPumpCenter;                            // BOOL m_bFailSteerPumpCenter;
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailSteerPumpSub;                               // BOOL m_bFailSteerPumpSub;
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)] public bool[] IsFailEngine;                    // BOOL m_bFailEngine[2];
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)] public bool[] IsFailTurbine;                   // BOOL m_bFailTurbine[2];
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)] public bool[] IsFailPitch;                     // BOOL m_bFailPitch[2];
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailGyroAbnormal;                               // BOOL m_bFailGyroAbnormal;
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailGyroFail;                                   // BOOL m_bFailGyroFail;
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailGPS;                                        // BOOL m_bFailGPS;
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailLOG;                                        // BOOL m_bFailLOG;
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailECHO;                                       // BOOL m_bFailECHO;

    // ===== Engine Control =====
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public double[] PitchTransv;                 // double m_PitchTransv[2]; -100 ~ 100

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsDieselStart;                   // BOOL m_bDieselStart[3];
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsDieselRun;                     // BOOL m_bDieselRun[3];
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] DieselCmd;                   // double m_DieselCmd[3]; 지령 회전수
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] DieselRPM;                   // double m_DieselRPM[3]; Diesel Engine 회전수
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] DieselShaft;                 // double m_DieselShaft[3]; 축 회전수

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsTurbineStart;                  // BOOL m_bTurbineStart[3];
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsTurbineRun;                    // BOOL m_bTurbineRun[3];
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] TurbineCmd;                  // double m_TurbineCmd[3];
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] TurbineRPM;                  // double m_TurbineRPM[3]; Turbine Engine 회전수
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] TurbineShaft;                // double m_TurbineShaft[3];

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)] public bool[] IsThrusterExist;                 // BOOL m_bThrusterExist[2];
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public double[] ThrusterRPM;                 // double m_ThrusterRPM[2];

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] FuelTendency;                // double m_FuelTendency[3];
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public int[] EngineSel;                      // int m_iEngineSel[3]; ENG_DIESEL ~
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public int[] ManeuverMode;                   // int m_iManeuverMode[3]; MMODE_START ~

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsClutchDiesel;                  // BOOL m_bClutchDiesel[3]; Diesel engine clutch 명령
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsClutchDieselAck;               // BOOL m_bClutchDieselAck[3]; Diesel engine clutch 응답

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsClutchTurbine;                 // BOOL m_bClutchTurbine[3]; Turbine engine clutch 명령
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsClutchTurbineAck;              // BOOL m_bClutchTurbineAck[3];

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsSemiMode;                      // BOOL m_bSemiMode[3]; Engine Semi Mode
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public byte[] SemiDieselRPM;                   // BYTE m_bySemiDieselRPM[3];
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public byte[] SemiLongPitch;                   // BYTE m_bySemiLongPitch[2];
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public byte[] SemiTranPitch;                   // BYTE m_bySemiTranPitch[2];
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public byte[] VSPEngSpeed;                     // BYTE m_byVSPEngSpeed[2];

    public double MaxDieselRPM;                                   // double m_MaxDieselRPM;
    public double MaxTurbineRPM;                                  // double m_MaxTurbineRPM;

    // ===== 특수모듈 =====
    [MarshalAs(UnmanagedType.Bool)] public bool IsLanding;                                        // BOOL m_bLanding;
    [MarshalAs(UnmanagedType.Bool)] public bool IsTakeoff;                                        // BOOL m_bTakeoff;

    [MarshalAs(UnmanagedType.Bool)] public bool IsShot;                                           // BOOL bShot; 피격
    [MarshalAs(UnmanagedType.Bool)] public bool IsSink;                                           // BOOL bSink; 침몰
    [MarshalAs(UnmanagedType.Bool)] public bool IsLifeTube;                                       // BOOL bLifeTube; 구명대
    [MarshalAs(UnmanagedType.Bool)] public bool IsLifeBoat;                                       // BOOL bLifeBoat; 구명보트
    [MarshalAs(UnmanagedType.Bool)] public bool IsLifeFlare;                                      // BOOL bLifeFlare; LifeFlare
    [MarshalAs(UnmanagedType.Bool)] public bool IsBoatFlare;                                      // BOOL bBoatFlare; BoatFlare
    [MarshalAs(UnmanagedType.Bool)] public bool IsSonobuoy;                                       // BOOL bSonobuoy; Sonobuoy

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)] public ShipGun[] OwnShipGun;                // struct ShipGun stOwnShipGun[4];
    public LynxParking LynxParking;                      // struct LynxParking m_stLynxParking;

    public int ViewPoint;                                         // int lViewPoint; 뷰포인트
    public int ViewShipNum;                                       // int nViewShipNum; 현재 선택 선박 ID
    public int ZoomInOut;                                         // int nZoomInOut; 줌인 줌아웃

    // ===== ETC =====
    [MarshalAs(UnmanagedType.Bool)] public bool IsFinStabilizerOn;                                // BOOL m_bFinStabilizerOn;
    public ushort NFUCommand;                                     // WORD m_wNFUCommand; Values for Non-Follow-Up mode
    public byte SteeringSel;                                      // BYTE m_bySteeringSel; Values for Steering System Pump

    public ushort SteeringMode;                                   // WORD m_wSteeringMode; [I] Steering mode
    public double ComdAutoCourse;                                 // double m_ComdAutoCourse; [P] Commanded autopilot course [deg]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public ushort[] ZDir;                        // WORD m_wZDir[2]; [?] Z-drive engine direction (0-359 degrees)

    // ===== Traffic Ship Information =====
    public double ServerRatio;                                    // double dServerRatio; 성능개선 측정용 사용
    public double ServerWaterDepth;                               // double dServerWaterDepth; 성능개선 측정용 사용
    [MarshalAs(UnmanagedType.U1)] public bool IsCheckDepthEdit;                                 // bool bCheckDepthEdit; 성능개선 측정용 사용
    [MarshalAs(UnmanagedType.U1)] public bool IsDepthInstructor;                                // bool bDepthInstructor; 성능개선 측정용 사용
    public WinchPoint TugWinchPoint;                     // struct ST_WINCH_POINT m_stTugWinchPoint;
    public IntPtr TShips;   // 원본 TShip* m_pTShip (포인터 → IntPtr, 실제 배열은 별도 마샬링)
}
