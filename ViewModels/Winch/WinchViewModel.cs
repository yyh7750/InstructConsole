using System.Collections.Generic;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InstructConsole.Models.Tug;
using InstructConsole.Models.Winch;
using InstructConsole.Services.Core;

namespace InstructConsole.ViewModels.Winch;

/// <summary>
/// 윈치(계류) 제어 ViewModel. 원본 <c>CWinchDlg</c> 참조.
/// 초크(NO_CHOCK=22)별 계류줄을 볼라드에 연결하고 명령/장력을 조작, 단선하중 설정/초기화 포함.
/// 윈치 명령 코드 원시값을 미이어 계류 레버로 해석해서 레벨(Hold/Heave In/Pay Out)로 출력한다(Reload).
/// </summary>
public sealed partial class WinchViewModel : ObservableObject
{
    private readonly IInstructor _instructor;

    public WinchViewModel(IInstructor instructor)
    {
        _instructor = instructor;
        for (int i = 0; i < TugChockPositions.Count; i++)
        {
            Lines.Add(new WinchLineViewModel(i, _instructor.SetWinch));
        }
        Reload();
    }

    public ObservableCollection<WinchLineViewModel> Lines { get; } = new();

    /// <summary>연결 가능한 볼라드 이름(콤보 목록).</summary>
    public ObservableCollection<string> BollardNames { get; } = new();

    /// <summary>윈치 명령 레벨(콤보 목록).</summary>
    public IReadOnlyList<string> CommandNames { get; } = new[] { "Hold", "Heave In", "Pay Out" };

    [ObservableProperty] private double _breakingLoad;       // 현재 단선하중
    [ObservableProperty] private double _setBreakingLoad;    // 설정 목표값
    [ObservableProperty] private double _initBreakingLoad;   // 초기(상한) 기준값
    [ObservableProperty] private string _breakingLoadMessage = string.Empty;

    /// <summary>현재 상태를 읽어서 표시값을 갱신한다.</summary>
    public void Reload()
    {
        WinchState s = _instructor.GetWinchState();

        BollardNames.Clear();
        foreach (string name in s.BollardNames) BollardNames.Add(name);

        BreakingLoad = s.BrkLoad;
        SetBreakingLoad = s.BrkLoad;
        InitBreakingLoad = s.InitBrkLoad;
        BreakingLoadMessage = string.Empty;

        for (int i = 0; i < Lines.Count && i < s.Lines.Count; i++)
        {
            Lines[i].Load(s.Lines[i]);
        }
    }

    /// <summary>원본 OnBnClickedBtnBrkloadSet: 초기값보다 클 때만 적용.</summary>
    [RelayCommand]
    private void ApplyBreakingLoad()
    {
        if (SetBreakingLoad > InitBreakingLoad)
        {
            _instructor.SetBreakingLoad(SetBreakingLoad);
            BreakingLoad = SetBreakingLoad;
            BreakingLoadMessage = string.Empty;
        }
        else
        {
            BreakingLoadMessage = $"단선하중은 초기값({InitBreakingLoad:F1})보다 커야 합니다.";
        }
    }

    /// <summary>원본 OnBnClickedBtnBrkloadInit: 초기값으로 되돌림.</summary>
    [RelayCommand]
    private void ResetBreakingLoad()
    {
        _instructor.SetBreakingLoad(InitBreakingLoad);
        BreakingLoad = InitBreakingLoad;
        SetBreakingLoad = InitBreakingLoad;
        BreakingLoadMessage = string.Empty;
    }
}
