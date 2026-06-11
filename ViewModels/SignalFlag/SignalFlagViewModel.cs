using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InstructConsole.Models.SignalFlag;
using InstructConsole.Services.Core;

namespace InstructConsole.ViewModels.SignalFlag;

/// <summary>
/// 신호기 설정 ViewModel. 원본 <c>CDlgSignalFlag</c> 참조.
/// 문자기/숫자기/특수기에서 깃발을 선택해 마스트의 4개 슬롯에 추가/삭제한다.
/// </summary>
public sealed partial class SignalFlagViewModel : ObservableObject
{
    private readonly IInstructor _instructor;
    // [마스트 위치 0-3][슬롯 0-3]
    private readonly FlagType[,] _data = CreateEmpty();

    // ─── 선택 가능 깃발 목록(정적) ──────────────────────────────────────────────────────────────
    public static IReadOnlyList<FlagItem> LetterFlags     { get; } = BuildLetterFlags();
    public static IReadOnlyList<FlagItem> NumberFlags     { get; } = BuildNumberFlags();
    public static IReadOnlyList<FlagItem> SubstituteFlags { get; } = BuildSubstituteFlags();

    // ─── 현재 위치의 슬롯 목록(4개 표시용) ──────────────────────────────────────────────────────
    public ObservableCollection<FlagType> CurrentSlots { get; } =
        new(new FlagType[] { FlagType.None, FlagType.None, FlagType.None, FlagType.None });

    // ─── 픽커에서 클릭된 깃발 ──────────────────────────────────────────────────────────────────
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddFlagCommand))]
    private FlagItem? _pickerSelectedFlag;

    // ─── 슬롯 목록에서 선택된 인덱스 (슬롯 삭제용) ────────────────────────────────────────────
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(DeleteSlotCommand))]
    private int _selectedSlotIndex = -1;

    // ─── 마스트 위치 선택(라디오 버튼) ──────────────────────────────────────────────────────────
    [ObservableProperty] private SignalPosition _selectedPosition = SignalPosition.PortOut;

    partial void OnSelectedPositionChanged(SignalPosition value) => RefreshCurrentSlots();

    public SignalFlagViewModel(IInstructor instructor)
    {
        _instructor = instructor;
        Reload();
    }

    /// <summary>엔진에서 현재 신호기 상태를 읽어서 표시를 갱신한다.</summary>
    public void Reload()
    {
        SignalFlagState state = _instructor.GetSignalFlagState();
        for (int p = 0; p < 4; p++)
            for (int s = 0; s < 4; s++)
                _data[p, s] = state.GetFlag((SignalPosition)p, s);
        RefreshCurrentSlots();
    }

    private void RefreshCurrentSlots()
    {
        int p = (int)SelectedPosition;
        for (int s = 0; s < 4; s++)
            CurrentSlots[s] = _data[p, s];
        AddFlagCommand.NotifyCanExecuteChanged();
    }

    // ─── 깃발 추가 ────────────────────────────────────────────────────────────────────────────────
    private bool CanAdd() =>
        PickerSelectedFlag is not null && CurrentSlots.Contains(FlagType.None);

    [RelayCommand(CanExecute = nameof(CanAdd))]
    private void AddFlag()
    {
        if (PickerSelectedFlag is null) return;
        int p = (int)SelectedPosition;
        for (int s = 0; s < 4; s++)
        {
            if (_data[p, s] == FlagType.None)
            {
                _data[p, s] = (FlagType)PickerSelectedFlag.Index;
                break;
            }
        }
        RefreshCurrentSlots();
        Apply(p);
        PickerSelectedFlag = null;
    }

    // ─── 슬롯 삭제 ────────────────────────────────────────────────────────────────────────────────
    private bool CanDelete() => (uint)SelectedSlotIndex < 4;

    [RelayCommand(CanExecute = nameof(CanDelete))]
    private void DeleteSlot()
    {
        int p = (int)SelectedPosition;
        int s = SelectedSlotIndex;
        if ((uint)s >= 4) return;
        _data[p, s] = FlagType.None;
        RefreshCurrentSlots();
        Apply(p);
        SelectedSlotIndex = -1;
    }

    // ─── 전체 초기화 ──────────────────────────────────────────────────────────────────────────────
    [RelayCommand]
    private void Reset()
    {
        int p = (int)SelectedPosition;
        for (int s = 0; s < 4; s++)
            _data[p, s] = FlagType.None;
        RefreshCurrentSlots();
        Apply(p);
    }

    private void Apply(int positionIndex)
    {
        _instructor.SetSignalFlag(new SignalFlagCommand(
            (SignalPosition)positionIndex,
            _data[positionIndex, 0],
            _data[positionIndex, 1],
            _data[positionIndex, 2],
            _data[positionIndex, 3]
        ));
    }

    // ─── 정적 목록 빌더 ──────────────────────────────────────────────────────────────────────────
    private static FlagType[,] CreateEmpty()
    {
        var arr = new FlagType[4, 4];
        for (int p = 0; p < 4; p++)
            for (int s = 0; s < 4; s++)
                arr[p, s] = FlagType.None;
        return arr;
    }

    private static IReadOnlyList<FlagItem> BuildLetterFlags()
    {
        string[] names =
        {
            "BLANK", "ALPHA", "BRAVO", "CHARLIE", "DELTA", "ECHO", "FOXTROT", "GOLF",
            "HOTEL", "INDIA", "JULIET", "KILO", "LIMA", "MIKE", "NOVEMBER", "OSCAR",
            "PAPA", "QUEBEC", "ROMEO", "SIERRA", "TANGO", "UNIFORM", "VICTORY",
            "WHISKEY", "XRAY", "YANKEE", "ZULU",
        };
        return names.Select((n, i) => new FlagItem(i, n)).ToArray();
    }

    private static IReadOnlyList<FlagItem> BuildNumberFlags()
    {
        string[] names =
        {
            "PENNANT ONE", "PENNANT TWO", "PENNANT THREE", "PENNANT FOUR", "PENNANT FIVE",
            "PENNANT SIX", "PENNANT SEVEN", "PENNANT EIGHT", "PENNANT NINE", "PENNANT ZERO",
            "ONE", "TWO", "THREE", "FOUR", "FIVE", "SIX", "SEVEN", "EIGHT", "NINE", "ZERO",
        };
        return names.Select((n, i) => new FlagItem(i + 27, n)).ToArray();
    }

    private static IReadOnlyList<FlagItem> BuildSubstituteFlags()
    {
        string[] names =
        {
            "ANSWER", "SCREEN", "DESIGNATION", "EMERGENCY", "FORMATION", "NEGATIVE",
            "PORT", "SQUADRON", "SUBDIVISION", "TURN", "CORPEN", "DIVISION", "FLOTILLA",
            "INTERROGATION", "PREPARATIVE", "SPEED", "STARBOARD", "STATION",
            "FIRST SUB", "SECOND SUB", "THIRD SUB", "FOURTH SUB",
        };
        return names.Select((n, i) => new FlagItem(i + 47, n)).ToArray();
    }
}
