using System.Runtime.InteropServices;

namespace InstructConsole.Models.Tug;

/// <summary>
/// 예인선 윈치 정보. (원본 C++ <c>ST_TUG_WINCH_INFO</c> 대응)
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 8)]
public struct TugWinchInfo
{
    public double LineLength;                                // dLineLength
    public float LineAngle;                                  // fLineAngle
    public double Tension;                                   // dTension

    /// <summary>방향별 예인력 (6 방향).</summary>
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
    public double[] TugForce;                                // dTugForce[6]

    /// <summary>초크 상태. 0:작업없음, 1:줄 던지고 연결 안됨, 2:연결 완료.</summary>
    public int ChockState;                                   // nChockState

    [MarshalAs(UnmanagedType.Bool)] public bool IsOverload;       // BOOL bOverload
    [MarshalAs(UnmanagedType.Bool)] public bool IsLowLevelAlarm;  // BOOL bLowLevelAlarm
}
