namespace InstructConsole.Models.SignalFlag;

/// <summary>
/// 신호기 설정 지령. 한 마스트 위치의 4개 슬롯을 한 번에 교체한다.
/// 비어 있는 슬롯은 <see cref="FlagType.None"/>으로 전달한다.
/// </summary>
public readonly record struct SignalFlagCommand(
    SignalPosition Position,
    FlagType Flag1 = FlagType.None,
    FlagType Flag2 = FlagType.None,
    FlagType Flag3 = FlagType.None,
    FlagType Flag4 = FlagType.None
);
