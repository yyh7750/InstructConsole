namespace InstructConsole.Services.Network;

/// <summary>
/// UDP 채널 설정. (원본 INI 의 PORT NO / SEND ADDRESS / SEND PORT NO 대응)
/// </summary>
public sealed class UdpChannelOptions
{
    /// <summary>수신 포트. (원본 [PORT NO])</summary>
    public int ReceivePort { get; init; }

    /// <summary>송신 대상 주소. (원본 [SEND ADDRESS])</summary>
    public string SendHost { get; init; } = "127.0.0.1";

    /// <summary>송신 대상 포트. (원본 [SEND PORT NO])</summary>
    public int SendPort { get; init; }
}
