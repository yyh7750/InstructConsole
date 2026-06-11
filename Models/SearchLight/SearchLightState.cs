namespace InstructConsole.Models.SearchLight;

/// <summary>
/// 전체 서치라이트 상태 스냅샷. 원본 <c>InstData.IsSpotLight/SpotBearing/SpotElevation/SpotWidth</c> 대응.
/// </summary>
public sealed record SearchLightState(SearchLightEntry[] Lights);
