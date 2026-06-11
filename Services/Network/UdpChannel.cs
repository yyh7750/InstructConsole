using System;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace InstructConsole.Services.Network;

/// <summary>
/// <see cref="IUdpChannel"/> 의 <see cref="UdpClient"/> 기반 구현.
/// 원본 <c>CUDPSocket</c>(MFC CSocket, SOCK_DGRAM)의 비동기 대체.
/// </summary>
public sealed class UdpChannel : IUdpChannel
{
    private readonly UdpChannelOptions _options;
    private UdpClient? _client;
    private CancellationTokenSource? _cts;
    private Task? _receiveLoop;

    public UdpChannel(UdpChannelOptions options)
    {
        _options = options;
    }

    public bool IsOpen => _client is not null;

    public event EventHandler<UdpDatagram>? DataReceived;

    public void Open()
    {
        if (IsOpen)
        {
            return;
        }

        _client = new UdpClient(_options.ReceivePort);
        _cts = new CancellationTokenSource();
        _receiveLoop = Task.Run(() => ReceiveLoopAsync(_client, _cts.Token));
    }

    public void Close()
    {
        _cts?.Cancel();
        _client?.Dispose();
        _client = null;
        _cts?.Dispose();
        _cts = null;
        _receiveLoop = null;
    }

    public async ValueTask SendAsync(ReadOnlyMemory<byte> data, CancellationToken cancellationToken = default)
    {
        if (_client is null)
        {
            throw new InvalidOperationException("UDP 채널이 열려 있지 않습니다. Open() 후 호출하세요.");
        }

        await _client.SendAsync(data, _options.SendHost, _options.SendPort, cancellationToken).ConfigureAwait(false);
    }

    private async Task ReceiveLoopAsync(UdpClient client, CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                UdpReceiveResult result = await client.ReceiveAsync(cancellationToken).ConfigureAwait(false);
                DataReceived?.Invoke(this, new UdpDatagram(result.Buffer, result.RemoteEndPoint));
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (ObjectDisposedException)
            {
                break;
            }
            catch (SocketException)
            {
                // 일시적 수신 오류는 무시하고 루프 유지 (원본도 OnReceive 에서 개별 처리)
            }
        }
    }

    public void Dispose() => Close();
}
