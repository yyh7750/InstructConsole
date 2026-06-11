using System.Runtime.InteropServices;

namespace InstructConsole.Models.Bridge;

/// <summary>
/// IOS → BridgeIOS 송신 데이터. (원본 C++ <c>ST_IOS_TO_BIOS_DATA</c> 대응)
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 8)]
public struct IosToBridgeData
{
    /// <summary>앵커 장력 [tonF]. 0:PORT, 1:STBD.</summary>
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
    public double[] AnchorTonF;   // double dAnchorTonF[2]

    /// <summary>용골 하 여유수심(UKC) [m].</summary>
    public double UKC;            // double dUKC

    [MarshalAs(UnmanagedType.Bool)] public bool IsNavLightFail;   // BOOL bNavLightFail
    [MarshalAs(UnmanagedType.Bool)] public bool IsSigLightFail;   // BOOL bSigLightFail

    /// <summary>고정 배열을 SizeConst 크기로 초기화한다(송신 직렬화 전 null 방지).</summary>
    public IosToBridgeData()
    {
        AnchorTonF = new double[2];
    }
}
