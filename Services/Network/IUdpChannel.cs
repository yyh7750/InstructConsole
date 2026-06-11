using System;
using System.Threading;
using System.Threading.Tasks;

namespace InstructConsole.Services.Network;

/// <summary>
/// 비동기 UDP 송수신 채널. 원본 <c>CUDPSocket</c> 의 WPF/.NET 대응.
/// 피처별 소켓 서비스(IOS/AIS/Flag/ECDIS 등)가 이 위에 프로토콜 파싱을 얹는다.
/// </summary>
public interface IUdpChannel : IDisposable
{
    /// <summary>채널이 열려 있는지 여부.</summary>
    bool IsOpen { get; }

    /// <summary>데이터그램 수신 시 발생(백그라운드 스레드). UI 갱신은 호출 측에서 디스패처로 마샬링.</summary>
    event EventHandler<UdpDatagram>? DataReceived;

    /// <summary>수신 포트 바인딩 + 수신 루프 시작.</summary>
    void Open();

    /// <summary>채널 종료.</summary>
    void Close();

    /// <summary>설정된 대상으로 데이터그램 송신.</summary>
    ValueTask SendAsync(ReadOnlyMemory<byte> data, CancellationToken cancellationToken = default);
}
