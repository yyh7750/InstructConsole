namespace InstructConsole.Models.Engine;

/// <summary>
/// 엔진 관련 도메인 상수(원본 <c>commonstruct.hpp</c> enum 값).
/// 클러치 BOOL 필드는 <c>CLUTCH_CONNECT=0</c>/<c>CLUTCH_DISCONNECT=1</c> 라 의미가 반전됨에 주의.
/// </summary>
public static class EngineConstants
{
    // Engine 종류 (ENG_*)
    public const int Diesel = 0;
    public const int Turbine = 1;
    public const int Codog = 2;

    // 추진/조타 장치 (MDEV_*)
    public const int MdevVsp = 3;

    // Ownship type (OWNSHIP_*)
    public const int OwnshipMhc = 4;

    // 기동 모드 (MMODE_*)
    public const int ManeuverStart = 0;
    public const int ManeuverNav = 1;
    public const int ManeuverHovering = 2;

    // Clutch (BOOL 저장값). CONNECT=0(false), DISCONNECT=1(true).
    public const bool ClutchConnectValue = false;
    public const bool ClutchDisconnectValue = true;
}
