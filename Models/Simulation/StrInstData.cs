using System;
using System.Runtime.InteropServices;
using InstructConsole.Models.Common;
using InstructConsole.Models.Ship;
using InstructConsole.Models.Traffic;

namespace InstructConsole.Models.Simulation;

[StructLayout(LayoutKind.Sequential, Pack = 8, CharSet = CharSet.Ansi)]
public struct StrInstData
{
    // ===== Header =====
    public uint StructSize;                            // m_dwStructSize

    // ===== Simulation Mode =====
    public ushort SimMode;                             // m_wSimMode
    public ushort SimSpeed;                            // m_wSimSpeed
    public ushort OutputStep;                          // m_wOutputStep
    public ushort OwnshipType;                         // m_wOwnshipType
    public ushort EngineType;                          // m_wEngineType
    public ushort MDevType;                            // m_wMDevType

    [MarshalAs(UnmanagedType.Bool)] public bool IsFinish;                              // m_bFinish
    [MarshalAs(UnmanagedType.Bool)] public bool IsRunning;                             // m_bRunning
    [MarshalAs(UnmanagedType.Bool)] public bool IsLanding;                             // m_bLanding
    [MarshalAs(UnmanagedType.Bool)] public bool IsTakeoff;                             // m_bTakeoff

    // ===== Identification =====
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 50)] public string SimulationID;        // m_szSimulationID[50]
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 50)] public string HarborName;          // m_szHarborName[50]
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 50)] public string ShipName;            // m_szShipName[50]
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 50)] public string CurrentFile;         // m_szCurrentFile[50]
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 50)] public string WaveFile;            // m_szWaveFile[50]

    // ===== Time =====
    public long TimeStart;                             // m_timeStart
    public double SimulationTime;                      // m_SimulationTime
    public double TimeStep;                            // m_TimeStep
    public double ToleranceRate;                       // m_ToleranceRate

    // ===== Engine / Propulsion =====
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public double[] AnchorTotalLength; // m_AnchorTotalLength[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] EngineValue;      // m_EngineValue[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public double[] PitchTransv;      // m_PitchTransv[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] DieselRPM;        // m_DieselRPM[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] TurbineRPM;       // m_TurbineRPM[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] DieselCmd;        // m_DieselCmd[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] TurbineCmd;       // m_TurbineCmd[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] DieselShaft;      // m_DieselShaft[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] TurbineShaft;     // m_TurbineShaft[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public double[] ThrusterRPM;      // m_ThrusterRPM[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] FuelTendency;     // m_FuelTendency[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)] public bool[] IsThrusterExist;      // m_bThrusterExist[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsDieselStart;        // m_bDieselStart[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsTurbineStart;       // m_bTurbineStart[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsDieselRun;          // m_bDieselRun[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsTurbineRun;         // m_bTurbineRun[3]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public int[] EngineSel;              // m_iEngineSel[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public int[] ManeuverMode;           // m_iManeuverMode[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsClutchDiesel;       // m_bClutchDiesel[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsClutchTurbine;      // m_bClutchTurbine[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsClutchDieselAck;    // m_bClutchDieselAck[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsClutchTurbineAck;   // m_bClutchTurbineAck[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsSemiMode;           // m_bSemiMode[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public byte[] SemiDieselRPM;        // m_bySemiDieselRPM[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public byte[] SemiLongPitch;        // m_bySemiLongPitch[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public byte[] SemiTranPitch;        // m_bySemiTranPitch[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public byte[] VSPEngSpeed;          // m_byVSPEngSpeed[2]

    public double MaxDieselRPM;                        // m_MaxDieselRPM
    public double MaxTurbineRPM;                       // m_MaxTurbineRPM

    [MarshalAs(UnmanagedType.Bool)] public bool IsCPP;                                 // m_bCPP
    [MarshalAs(UnmanagedType.Bool)] public bool IsFinStabilizerOn;                     // m_bFinStabilizerOn
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16, ArraySubType = UnmanagedType.Bool)] public bool[] IsAlarm;             // m_bAlarm[16]
    public ushort AnchorCount;                         // m_wAnchorCount
    public ushort NFUCommand;                          // m_wNFUCommand
    public byte SteeringSel;                           // m_bySteeringSel

    // ===== Instruct =====
    [MarshalAs(UnmanagedType.Bool)] public bool IsInstructDepth;                       // m_bInstructDepth
    [MarshalAs(UnmanagedType.Bool)] public bool IsInstructWind;                        // m_bInstructWind
    [MarshalAs(UnmanagedType.Bool)] public bool IsInstructWave;                        // m_bInstructWave
    [MarshalAs(UnmanagedType.Bool)] public bool IsInstructCurrent;                     // m_bInstructCurrent
    [MarshalAs(UnmanagedType.Bool)] public bool IsWindNoise;                           // m_bWindNoise

    // ===== Command Environment =====
    public double CmdWaterDepth;                       // m_CmdWaterDepth
    public double CmdWindSpeed;                         // m_CmdWindSpeed
    public double CmdWindDir;                           // m_CmdWindDir
    public double CmdWaveHeight;                        // m_CmdWaveHeight
    public double CmdWaveDir;                           // m_CmdWaveDir
    public double CmdCurrentSpeed;                      // m_CmdCurrentSpeed
    public double CmdCurrentDir;                        // m_CmdCurrentDir
    public double CmdCurrentHeight;                     // m_CmdCurrentHeight
    public double MagneticVar;                          // m_MagneticVar
    public double GyroHeading;                          // m_GyroHeading

    public ushort TugCount;                            // m_wTugCount
    public ushort NoClients;                           // m_wNoClients

    // ===== Bollard =====
    public ushort BollardCount;                        // m_wBollardCount
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = SimulationConstants.BollardCount)] public Position3D[] BollardPos; // m_BollardPos[NO_BOLLARD]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 50 * 20)] public byte[] BollardName;     // m_szBollardName[50][NO_BOLLARD]

    // ===== Initialization Packet =====
    public uint NetworkSimId;                          // m_dwNetworkSimId
    public int PacketId;                               // m_lPacketId
    public double OwnshipLength;                        // m_OwnshipLength
    public double OwnshipBeam;                          // m_OwnshipBeam
    public double OwnshipDraft;                         // m_OwnshipDraft
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = SimulationConstants.ChockCount)] public Position3D[] ChockPoint; // m_ChockPoint[NO_CHOCK]
    public uint TimeStepDW;                          // m_dwTimeStep
    public double DayTimeSecond;                       // m_DayTimeSecond
    public double VisibleRange;                        // m_VisibleRange
    public ushort Visibility;                          // m_wVisibility
    public byte DayCondition;                          // m_byDayCondition
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 50)] public string VisualScene;         // m_szVisualScene
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 50)] public string SituationDisp;       // m_szSituationDisp
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 50)] public string RadarLandmass;       // m_szRadarLandmass
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 50)] public string OwnshipBow;          // m_szOwnshipBow
    public uint HostAddress;                           // m_dwHostAddress
    public double WaveHeight;                           // m_WaveHeight
    public double WaveDirection;                        // m_WaveDirection
    public double HeightTide;                           // m_HeightTide
    public ushort TrafficCount;                        // m_wTrafficCount
    public LatLon OriginLatLon;                        // m_OriginLatLon
    public double MaxAheadRPM;                          // m_MaxAheadRPM
    public double MaxAsternRPM;                         // m_MaxAsternRPM
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public Position3D[] AnchorPoint; // m_AnchorPoint[2]
    [MarshalAs(UnmanagedType.Bool)] public bool IsTwinEngine;                          // m_bTwinEngine
    [MarshalAs(UnmanagedType.Bool)] public bool IsBridgeControl;                       // m_bBridgeControl

    // ===== Broadcast Packet =====
    public Position3D OwnshipPos;                      // m_OwnshipPos
    public double OwnshipHeading;                       // m_OwnshipHeading
    public double OwnshipPitch;                         // m_OwnshipPitch
    public double OwnshipRoll;                          // m_OwnshipRoll
    public double OwnshipLatVel;                        // m_OwnshipLatVel
    public double OwnshipLongVel;                       // m_OwnshipLongVel
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public double[] LatVel;           // m_LatVel[2]
    public double OwnTurningRate;                       // m_OwnTurningRate

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] RudderValue;      // m_RudderValue[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] RudderCommand;    // m_RudderCommand[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] RPM;              // m_RPM[3]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] BucketCommand;    // m_BucketCommand[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] BucketValue;      // m_BucketValue[3]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public double[] Pitch;            // m_Pitch[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public Position2D[] AnchorPos; // m_AnchorPos[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = SimulationConstants.ChockCount)] public MooringLine[] MooringLine; // m_MooringLine[NO_CHOCK]
    [MarshalAs(UnmanagedType.Bool)] public bool IsPositionFlag;                        // m_bPositionFlag
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7, ArraySubType = UnmanagedType.Bool)] public bool[] IsLightNav;           // m_bLightNav[7]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7, ArraySubType = UnmanagedType.Bool)] public bool[] IsLightSig1;          // m_bLightSig1[7]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8, ArraySubType = UnmanagedType.Bool)] public bool[] IsLightSig2;          // m_bLightSig2[8]
    public uint SystemTime;                            // m_dwSystemTime
    public ushort SteeringMode;                        // m_wSteeringMode
    public double ComdAutoCourse;                      // m_ComdAutoCourse
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = SimulationConstants.SpotlightCount, ArraySubType = UnmanagedType.Bool)] public bool[] IsSpotLight;   // m_bSpotLight[NO_SPOTLIGHT]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = SimulationConstants.SpotlightCount)] public double[] SpotBearing;   // m_SpotBearing[NO_SPOTLIGHT]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = SimulationConstants.SpotlightCount)] public double[] SpotElevation; // m_SpotElevation[NO_SPOTLIGHT]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = SimulationConstants.SpotlightCount)] public double[] SpotWidth;     // m_SpotWidth[NO_SPOTLIGHT]
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailRadar;                           // m_bFailRadar
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailSteeringWheel;                   // m_bFailSteeringWheel
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailSteeringWheel2;                  // m_bFailSteeringWheel2
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailSteerPumpMain;                   // m_bFailSteerPumpMain
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailSteerPumpCenter;                 // m_bFailSteerPumpCenter
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailSteerPumpSub;                    // m_bFailSteerPumpSub
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)] public bool[] IsFailEngine;         // m_bFailEngine[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)] public bool[] IsFailTurbine;        // m_bFailTurbine[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)] public bool[] IsFailPitch;          // m_bFailPitch[2]
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailGyroAbnormal;                    // m_bFailGyroAbnormal
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailGyroFail;                        // m_bFailGyroFail
    public double WaterDepth;                          // m_WaterDepth
    public double WindSpeed;                           // m_WindSpeed
    public double WindDir;                             // m_WindDir
    public double WindRelSpeed;                        // m_WindRelSpeed
    public double WindRelDir;                          // m_WindRelDir
    public double CurrentSet;                          // m_CurrentSet
    public double CurrentDrift;                        // m_CurrentDrift
    public LatLon LatLon;                              // m_LatLon
    public LatLon GPSLatLon;                           // m_GPSLatLon
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public ushort[] AnchStatus;       // m_wAnchStatus[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public double[] AnchLength;       // m_AnchLength[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)] public bool[] IsThrusterOn;         // m_bThrusterOn[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public double[] ThrustCmd;        // m_ThrustCmd[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public double[] ThrusterThrust;   // m_ThrusterThrust[2]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] EngineCommand;    // m_EngineCommand[3]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public ushort[] ZDir;             // m_wZDir[2]
    [MarshalAs(UnmanagedType.Bool)] public bool IsOwnshipWhistle;                      // m_bOwnshipWhistle
    [MarshalAs(UnmanagedType.Bool)] public bool IsAccident;                            // m_bAccident
    [MarshalAs(UnmanagedType.Bool)] public bool IsThunder;                             // m_bThunder
    [MarshalAs(UnmanagedType.Bool)] public bool IsBuzzer;                              // m_bBuzzer

    public ShipFlag ShipFlag;                 // m_stShipFlag
    public ShipShape ShipShape;               // m_stShipShape

    [MarshalAs(UnmanagedType.Bool)] public bool LightIntensity;                        // cLightIntensity
    public int ViewPoint;                              // lViewPoint

    // ===== HJIN =====
    [MarshalAs(UnmanagedType.Bool)] public bool IsShot;                                // bShot
    [MarshalAs(UnmanagedType.Bool)] public bool IsSink;                                // bSink
    [MarshalAs(UnmanagedType.Bool)] public bool IsLifeTube;                            // bLifeTube
    [MarshalAs(UnmanagedType.Bool)] public bool IsLifeBoat;                            // bLifeBoat
    [MarshalAs(UnmanagedType.Bool)] public bool IsLifeFlare;                           // bLifeFlare
    [MarshalAs(UnmanagedType.Bool)] public bool IsBoatFlare;                           // bBoatFlare
    [MarshalAs(UnmanagedType.Bool)] public bool IsSonobuoy;                            // bSonobuoy

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)] public ShipGun[] OwnShipGun;     // stOwnShipGun[4]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 14, ArraySubType = UnmanagedType.Bool)] public bool[] IsDeckLight;         // bDeckLight[14]

    public LynxParking LynxParking;           // m_stLynxParking

    public int ViewShipNum;                            // nViewShipNum
    public int ZoomInOut;                              // nZoomInOut

    // ===== PCB =====
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)] public bool[] IsClutchControl;      // m_bClutchControl[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)] public bool[] IsClutchStatus;       // m_bClutchStatus[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsLocalControl;       // m_bLocalControl[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsEcrControl;         // m_bEcrControl[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsEcrAccept;          // m_bEcrAccept[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsEcrRequest;         // m_bEcrRequest[3]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsBucketPressure;     // m_bBucketPressure[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsPumpOn;             // m_bPumpOn[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsPumpCooling;        // m_bPumpCooling[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsPumpControl;        // m_bPumpControl[3]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsBridgeRequest;      // m_bBridgeRequest[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsBridgeAccept;       // m_bBridgeAccept[3]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.Bool)] public bool[] IsPumpStart;          // m_bPumpStart[3]

    [MarshalAs(UnmanagedType.Bool)] public bool IsRudderParallel;                      // m_bRudderParallel
    [MarshalAs(UnmanagedType.Bool)] public bool IsEngineParallel;                      // m_bEngineParallel

    // ===== Wheel Command =====
    [MarshalAs(UnmanagedType.Bool)] public bool IsWheelLeverControl;                   // bWheelLeverControl
    public double SteeringCommand;                     // m_dSteeringCommand

    public int WeatherParam;                           // nWeatherParam
    public int CloudParam;                             // nCloudParam
    public int NightParam;                             // nNightParam

    [MarshalAs(UnmanagedType.Bool)] public bool IsFailGPS;                             // m_bFailGPS
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailLOG;                             // m_bFailLOG
    [MarshalAs(UnmanagedType.Bool)] public bool IsFailECHO;                            // m_bFailECHO

    public int ClashSound;                             // nClashSound
    public uint EngineTypeDW;                          // m_dwEngineType

    [MarshalAs(UnmanagedType.Bool)] public bool IsCheckEMSN;                           // m_bCheckEMSN

    // ===== DIS =====
    public int DISLight;                               // nDISLight
    [MarshalAs(UnmanagedType.Bool)] public bool IsDISRunningLight;                     // bDISRunningLight
    public int DISObject;                              // nDISObject

    // ===== Traffic =====
    public IntPtr StrTShips;   // 원본 STRTShip* m_pSTRTShip (포인터 → IntPtr)
}
