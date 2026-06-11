using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InstructConsole.Models.Common;
using InstructConsole.Models.SearchLight;
using InstructConsole.Services.Core;

namespace InstructConsole.ViewModels.SearchLight;

/// <summary>
/// 서치라이트 제어 ViewModel. 원본 <c>CSearchLightDlg</c> 참조.
/// SpotLight1/2 선택 후 전원·방위·고각·빔폭을 설정한다.
/// </summary>
public sealed partial class SearchLightViewModel : ObservableObject
{
    private readonly IInstructor _instructor;

    public SearchLightViewModel(IInstructor instructor)
    {
        _instructor = instructor;
        Reload();
    }

    // ─── 라이트 선택 ──────────────────────────────────────────────────────────────────────────────
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsLight1Selected))]
    [NotifyPropertyChangedFor(nameof(IsLight2Selected))]
    private int _selectedIndex;   // 0 = Light1, 1 = Light2

    public bool IsLight1Selected
    {
        get => SelectedIndex == 0;
        set { if (value) SelectedIndex = 0; }
    }

    public bool IsLight2Selected
    {
        get => SelectedIndex == 1;
        set { if (value) SelectedIndex = 1; }
    }

    // ─── 현재 라이트 상태 ────────────────────────────────────────────────────────────────────────
    [ObservableProperty] private bool _isUsed;
    [ObservableProperty] private double _bearing;    // 0-360 deg
    [ObservableProperty] private double _elevation;
    [ObservableProperty] private double _width;

    public double BearingMax => 360.0;
    public double ElevationMax => 90.0;
    public double WidthMax => 90.0;

    // ─── 라이트 선택 변경 시 현재 상태 로드 ────────────────────────────────────────────────────
    partial void OnSelectedIndexChanged(int value) => LoadFromState(_instructor.GetSearchLightState(), value);

    // ─── 속성 변경 시 엔진 반영 ─────────────────────────────────────────────────────────────────
    partial void OnIsUsedChanged(bool value) =>
        _instructor.SetSearchLight(new SearchLightCommand { Index = SelectedIndex, Power = value });

    partial void OnBearingChanged(double value)
    {
        double clamped = value < 0 ? value + 360.0 : value;
        _instructor.SetSearchLight(new SearchLightCommand { Index = SelectedIndex, Bearing = clamped });
    }

    partial void OnElevationChanged(double value) =>
        _instructor.SetSearchLight(new SearchLightCommand { Index = SelectedIndex, Elevation = value });

    partial void OnWidthChanged(double value) =>
        _instructor.SetSearchLight(new SearchLightCommand { Index = SelectedIndex, Width = value });

    // ─── 상태 로드 ───────────────────────────────────────────────────────────────────────────────
    public void Reload()
    {
        SearchLightState state = _instructor.GetSearchLightState();
        LoadFromState(state, SelectedIndex);
    }

    private void LoadFromState(SearchLightState state, int index)
    {
        if (state.Lights.Length == 0 || (uint)index >= state.Lights.Length)
        {
            IsUsed = false;
            Bearing = 0.0;
            Elevation = 0.0;
            Width = 0.0;
            return;
        }
        SearchLightEntry e = state.Lights[index];
        IsUsed = e.Power;
        Bearing = e.Bearing;
        Elevation = e.Elevation;
        Width = e.Width;
    }
}
