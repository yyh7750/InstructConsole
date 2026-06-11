namespace InstructConsole.Models.Common;

/// <summary>
/// 시뮬레이션 전역 상수. (원본 C++ <c>commonstruct.hpp</c> / <c>AP32.h</c> 의 #define 대응)
/// </summary>
public static class SimulationConstants
{
    /// <summary>스포트라이트 개수.</summary>
    public const int SpotlightCount = 2;

    /// <summary>계류삭(Mooring line) 개수.</summary>
    public const int MooringCount = 10;

    /// <summary>초크(Chock) 개수. [1-10] 좌현, [12-21] 우현, [0] 선수, [11] 선미.</summary>
    public const int ChockCount = 22;

    /// <summary>볼라드(Bollard) 개수.</summary>
    public const int BollardCount = 20;

    /// <summary>엔진 텔레그래프 단수.</summary>
    public const int EngineTelegraphCount = 16;

    /// <summary>엔진 모드 개수.</summary>
    public const int EngineModeCount = 3;

    /// <summary>DB 이름 문자열 길이.</summary>
    public const int StringLength = 15;

    /// <summary>선체 외곽 포인트 개수.</summary>
    public const int ShipPointCount = 15;

    /// <summary>최대 교통선 개수.</summary>
    public const int MaxTrafficShipCount = 200;

    /// <summary>1해리(nautical mile) [m]. 속도 m/s ↔ knots 환산용. (원본 <c>#define NMILE 1852.0</c>)</summary>
    public const double NMile = 1852.0;

    /// <summary>좌현(Port) 엔진/방향타/스러스터 배열 인덱스. (원본 <c>#define PORT 0</c>)</summary>
    public const int Port = 0;

    /// <summary>우현(Starboard) 엔진/방향타/스러스터 배열 인덱스. (원본 <c>#define STBD 1</c>)</summary>
    public const int Stbd = 1;

    /// <summary>선수(Bow) 스러스터/횡속도 배열 인덱스. (원본 <c>#define BOW 0</c>)</summary>
    public const int Bow = 0;

    /// <summary>선미(Stern) 스러스터/횡속도 배열 인덱스. (원본 <c>#define STERN 1</c>)</summary>
    public const int Stern = 1;
}
