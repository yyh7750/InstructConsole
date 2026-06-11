using System;
using System.Threading;
using System.Threading.Tasks;
using InstructConsole.Models.Bridge;
using InstructConsole.Services.Marshalling;
using InstructConsole.Services.Network;

namespace InstructConsole.Services.Ios;

/// <summary>
/// <see cref="IBridgeIosService"/> 구현. <see cref="IUdpChannel"/> 위에
/// <see cref="StructConverter"/> 로 구조체 ↔ 바이트 변환을 얹는다. 원본 <c>CBridgeIOSSocket</c> 대응.
/// </summary>
public sealed class BridgeIosService : IBridgeIosService
{
    private static readonly int ReceiveSize = StructConverter.SizeOf<BridgeToIosData>();

    private readonly IUdpChannel _channel;

    public BridgeIosService(IUdpChannel channel)
    {
        _channel = channel;
        _channel.DataReceived += OnDatagram;
    }

    public bool IsOpen => _channel.IsOpen;

    public event EventHandler<BridgeToIosData>? DataReceived;

    public void Open() => _channel.Open();

    public void Close() => _channel.Close();

    public ValueTask SendAsync(IosToBridgeData data, CancellationToken cancellationToken = default)
        => _channel.SendAsync(StructConverter.ToBytes(data), cancellationToken);

    private void OnDatagram(object? sender, UdpDatagram datagram)
    {
        // 원본 CBridgeIOSSocket::OnReceive 는 타입 태그 없이 구조체를 그대로 수신한다.
        if (datagram.Data.Length < ReceiveSize)
        {
            return;
        }

        BridgeToIosData data = StructConverter.FromBytes<BridgeToIosData>(datagram.Data);
        DataReceived?.Invoke(this, data);
    }

    public void Dispose()
    {
        _channel.DataReceived -= OnDatagram;
        _channel.Dispose();
    }
}
