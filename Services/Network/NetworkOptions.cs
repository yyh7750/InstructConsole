namespace InstructConsole.Services.Network;

/// <summary>
/// 네트워크 채널 설정 묶음. appsettings.json 의 "Network" 섹션에 바인딩된다.
/// (원본의 소켓별 INI 설정 대응)
/// </summary>
public sealed class NetworkOptions
{
    public const string SectionName = "Network";

    /// <summary>BridgeIOS 채널 설정. (원본 INI [BRIDGE IOS SOCKET])</summary>
    public UdpChannelOptions BridgeIos { get; init; } = new();
}
