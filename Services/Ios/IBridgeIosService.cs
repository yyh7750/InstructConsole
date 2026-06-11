using System;
using System.Threading;
using System.Threading.Tasks;
using InstructConsole.Models.Bridge;

namespace InstructConsole.Services.Ios;

/// <summary>
/// BridgeIOS 양방향 UDP 통신 서비스. 원본 <c>CBridgeIOSSocket</c> 의 WPF 대응.
/// 수신: <see cref="BridgeToIosData"/> (Bridge → IOS), 송신: <see cref="IosToBridgeData"/> (IOS → Bridge).
/// </summary>
public interface IBridgeIosService : IDisposable
{
    /// <summary>채널이 열려 있는지 여부.</summary>
    bool IsOpen { get; }

    /// <summary>BridgeIOS 데이터 수신 시 발생(백그라운드 스레드).</summary>
    event EventHandler<BridgeToIosData>? DataReceived;

    /// <summary>수신 시작.</summary>
    void Open();

    /// <summary>종료.</summary>
    void Close();

    /// <summary>IOS → Bridge 데이터 송신.</summary>
    ValueTask SendAsync(IosToBridgeData data, CancellationToken cancellationToken = default);
}
