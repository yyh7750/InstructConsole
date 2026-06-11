using System.Collections.Generic;

namespace InstructConsole.Models.Traffic;

/// <summary>
/// 엔진이 보유한 교통선 스냅샷(스레드 안전 복사본). 원본 <c>InstData.m_pTShip</c> + <c>m_wTrafficCount</c> + <c>Instructor::m_nTugCout</c> 대응.
/// </summary>
/// <param name="Ships">교통선 배열(자선 제외).</param>
/// <param name="Count">유효 개수.</param>
/// <param name="TugCount">예인선 개수(뒤쪽 N개).</param>
public sealed record TrafficSnapshot(IReadOnlyList<TrafficShip> Ships, int Count, int TugCount);
