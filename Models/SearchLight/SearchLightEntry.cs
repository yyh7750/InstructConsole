namespace InstructConsole.Models.SearchLight;

/// <summary>서치라이트 하나의 현재 상태 스냅샷.</summary>
public sealed record SearchLightEntry(
    bool Power,
    double Bearing,
    double Elevation,
    double Width);
