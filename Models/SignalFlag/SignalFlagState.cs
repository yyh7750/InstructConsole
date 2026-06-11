namespace InstructConsole.Models.SignalFlag;

/// <summary>
/// 신호기 현재 상태. 4개 마스트 위치 × 4개 슬롯을 보관한다.
/// </summary>
public readonly struct SignalFlagState
{
    // [position 0-3][slot 0-3]
    private readonly FlagType[,]? _flags;

    internal SignalFlagState(FlagType[,] flags) => _flags = flags;

    /// <summary>지정 위치/슬롯의 깃발 종류를 반환한다. 범위 초과 시 <see cref="FlagType.None"/>.</summary>
    public FlagType GetFlag(SignalPosition position, int slot)
    {
        if (_flags is null) return FlagType.None;
        int p = (int)position;
        return (uint)p < 4 && (uint)slot < 4 ? _flags[p, slot] : FlagType.None;
    }
}
