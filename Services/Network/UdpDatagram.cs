using System.Net;

namespace InstructConsole.Services.Network;

/// <summary>
/// 수신한 UDP 데이터그램 1건. (원본 OnReceive 의 수신 버퍼 + 송신자 대응)
/// </summary>
public readonly struct UdpDatagram(byte[] data, IPEndPoint remoteEndPoint)
{
    /// <summary>수신 페이로드 바이트.</summary>
    public byte[] Data { get; } = data;

    /// <summary>송신자 종단점.</summary>
    public IPEndPoint RemoteEndPoint { get; } = remoteEndPoint;
}
