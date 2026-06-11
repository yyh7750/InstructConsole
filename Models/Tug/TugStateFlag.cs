using System;

namespace InstructConsole.Models.Tug;

/// <summary>
/// 예인선 상태 플래그(비트). 원본 <c>commonstruct.hpp</c> 의 <c>TUGFLAG_*</c> enum 대응.
/// <see cref="TrafficShip.TugFlag"/> 값(읽기 전용; 솔버가 갱신).
/// </summary>
[Flags]
public enum TugStateFlag : ushort
{
    None = 0,
    Run = 0x01,        // 이동 중
    Wait = 0x02,       // 운용 명령 대기
    TL = 0x04,         // Towing Line 상
    Alongside = 0x08,  // 선측 접안
    Connect = 0x10,    // 연결됨
    Push = 0x20,       // 미는 중
    Pull = 0x40,       // 당기는 중
    Tow = 0x80,        // Tow 위치
}
