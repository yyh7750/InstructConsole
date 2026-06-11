namespace InstructConsole.ViewModels.SignalFlag;

/// <summary>신호기 선택 목록의 표시 항목. Index는 <see cref="Models.SignalFlag.FlagType"/> 정수값과 동일.</summary>
public sealed record FlagItem(int Index, string Name);
