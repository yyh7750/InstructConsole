namespace InstructConsole.Models.Simulation;

/// <summary>
/// IOS 종류. (원본 C++ commonstruct.hpp 의 <c>IOS_TYPE_*</c> enum 대응)
/// InstData.IOSType 해석에 사용.
/// </summary>
public enum IosType
{
    General = 0,   // IOS_TYPE_GENERAL
    Azimuth,       // IOS_TYPE_AZIMUTH
    Tug,           // IOS_TYPE_TUG
    Dp,            // IOS_TYPE_DP
}
