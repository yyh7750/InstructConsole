namespace InstructConsole.Models.Simulation;

/// <summary>
/// 패킷 ID 센티넬 값. (원본 C++ commonstruct.hpp 의 <c>PACK_*</c> enum 대응)
/// InstData.PacketId 가 0 이상이면 경과 시간 단위, 음수면 아래 제어 코드.
/// </summary>
public static class PacketCode
{
    public const int Runtime = 0;     // PACK_RUNTIME
    public const int Init = -1;       // PACK_INIT
    public const int Freeze = -2;     // PACK_FREEZE
    public const int Reboot = -3;     // PACK_REBOOT
    public const int Halt = -4;       // PACK_HALT
    public const int Diverge = -5;    // PACK_DIVERGE
    public const int Reset = -6;      // PACK_RESET
    public const int Ready = -7;      // PACK_READY
    public const int Null = -8;       // PACK_NULL
    public const int Stop = -8;       // PACK_STOP (= PACK_NULL)
    public const int Cmd = -9;        // PACK_CMD
    public const int Ack = -11;       // PACK_ACK
    public const int TsInit = -12;    // PACK_TSINIT
    public const int Quit = -999;     // PACK_QUIT
}
