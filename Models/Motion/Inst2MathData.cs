using System;
using System.Runtime.InteropServices;
using InstructConsole.Models.Common;
using InstructConsole.Models.Tug;

namespace InstructConsole.Models.Motion;

/// <summary>
/// 원본 Inst2MathData (IOS→Math 명령 패킷).
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 8, CharSet = CharSet.Ansi)]
public struct Inst2MathData
{
    public uint PacketNo;                                                                       // m_uPacketNo
    public uint PacketSize;                                                                      // m_uPacketSize

    [MarshalAs(UnmanagedType.Bool)] public bool IsFinish;                                        // m_bFinish

    public int SimSpeed;                                                                         // m_iSimSpeed
    public int SteeringMode;                                                                     // m_iSteeringMode
    public int NFUCommand;                                                                       // m_iNFUCommand

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public int[] CommandAnchor;             // m_iCommandAnchor[2]

    public int NoTShip;                                                                          // m_iNoTShip
    public int NoTug;                                                                            // m_iNoTug

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public int[] ManeuverMode;              // m_iManeuverMode[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public int[] EngineSel;                 // m_iEngineSel[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public int[] SemiDieselRPM;             // m_iSemiDieselRPM[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public int[] SemiLongPitch;             // m_iSemiLongPitch[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public int[] SemiTranPitch;             // m_iSemiTranPitch[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public int[] VSPEngSpeed;               // m_iVSPEngSpeed[2]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public double[] CommandRudderAngle;     // m_CommandRudderAngle[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public double[] CommandEngine;          // m_CommandEngine[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public double[] CommandThruster;        // m_CommandThruster[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public double[] CommandDiesel;          // m_CommandDiesel[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public double[] CommandTurbine;         // m_CommandTurbine[2]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)] public bool[] IsClutchDiesel;    // m_bClutchDiesel[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)] public bool[] IsClutchTurbine;   // m_bClutchTurbine[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)] public bool[] IsSemiMode;        // m_bSemiMode[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)] public bool[] IsFailDiesel;      // m_bFailDiesel[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)] public bool[] IsFailTurbine;     // m_bFailTurbine[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)] public bool[] IsActiveDiesel;    // m_bActiveDiesel[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)] public bool[] IsActiveTurbine;   // m_bActiveTurbine[2]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)] public bool[] IsFailCPP;         // m_bFailCPP[2]

    [MarshalAs(UnmanagedType.Bool)] public bool IsFinStabilizerOn;                               // m_bFinStabilizerOn
    [MarshalAs(UnmanagedType.Bool)] public bool IsInstructDepth;                                 // m_bInstructDepth
    [MarshalAs(UnmanagedType.Bool)] public bool IsInstructWind;                                  // m_bInstructWind
    [MarshalAs(UnmanagedType.Bool)] public bool IsInstructWave;                                  // m_bInstructWave
    [MarshalAs(UnmanagedType.Bool)] public bool IsInstructCurrent;                               // m_bInstructCurrent
    [MarshalAs(UnmanagedType.Bool)] public bool IsWindNoise;                                     // m_bWindNoise
    [MarshalAs(UnmanagedType.Bool)] public bool IsLanding;                                       // m_bLanding
    [MarshalAs(UnmanagedType.Bool)] public bool IsTakeoff;                                       // m_bTakeoff
    [MarshalAs(UnmanagedType.Bool)] public bool IsTShipNewPos;                                   // m_bTShipNewPos

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2, ArraySubType = UnmanagedType.Bool)] public bool[] IsFailSteerPump;   // m_bFailSteerPump[2]

    public int TShipID;                                                                          // m_iTShipID

    public double Depth;                                                                         // m_Depth
    public double WindSpeed;                                                                     // m_WindSpeed
    public double WindDir;                                                                       // m_WindDir
    public double WaveHeight;                                                                    // m_WaveHeight
    public double WaveDir;                                                                       // m_WaveDir
    public double CurrentSpeed;                                                                  // m_CurrentSpeed
    public double CurrentDir;                                                                    // m_CurrentDir
    public double CurrentHeight;                                                                 // m_CurrentHeight

    public ushort SimMode;                                                                       // m_wSimMode

    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)] public string PSShipName;               // m_szPSShipName

    public TugWinchCommand OwnTugCmd;                                                            // m_OwnTugCmd

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)] public double[] PSAccel;                // m_dPSAccel[6]
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)] public double[] PSVelocity;             // m_dPSVelocity[6]

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public double[] DP_ThrusterCmd;         // m_dDP_ThrusterCmd[3]

    [MarshalAs(UnmanagedType.Bool)] public bool IsAuto_All;                                      // m_bAuto_All
    [MarshalAs(UnmanagedType.Bool)] public bool IsAuto_Surge;                                    // m_bAuto_Surge
    [MarshalAs(UnmanagedType.Bool)] public bool IsAuto_Sway;                                     // m_bAuto_Sway
    [MarshalAs(UnmanagedType.Bool)] public bool IsAuto_Yaw;                                      // m_bAuto_Yaw

    public int Joystick_x;                                                                       // m_nJoystick_x
    public int Joystick_y;                                                                       // m_nJoystick_y
    public int Joystick_z;                                                                       // m_nJoystick_z

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = SimulationConstants.ChockCount)] public Inst2MathMLine[] MLine;     // m_MLine[NO_CHOCK]

    public IntPtr TShip;   // 원본 Inst2MathTShip* m_pTShip (포인터→IntPtr)
    public IntPtr Tug;     // 원본 Inst2MathTug* m_pTug (포인터→IntPtr)

    public double BrkLoad;                                                                       // m_dBrkLoad
}
