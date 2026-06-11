using System;
using CommunityToolkit.Mvvm.ComponentModel;
using InstructConsole.Models.Light;

namespace InstructConsole.ViewModels.Light;

/// <summary>
/// 등화 한 항목(체크박스) ViewModel. 그룹/인덱스/라벨을 들고, 토글 시 부모로 콜백한다.
/// 부모(<see cref="LightViewModel"/>)가 엔진 반영·상호배타·리로드를 일괄 처리한다.
/// </summary>
public sealed partial class LightToggleViewModel : ObservableObject
{
    private readonly Action<LightToggleViewModel>? _changed;
    private bool _suppress;

    public LightToggleViewModel(LightGroup group, int index, string caption, Action<LightToggleViewModel>? changed)
    {
        Group = group;
        Index = index;
        Caption = caption;
        _changed = changed;
    }

    public LightGroup Group { get; }
    public int Index { get; }
    public string Caption { get; }

    [ObservableProperty] private bool _isOn;

    partial void OnIsOnChanged(bool value)
    {
        if (!_suppress) _changed?.Invoke(this);
    }

    /// <summary>콜백 없이 표시값만 설정(리로드/상호배타 연동 갱신용).</summary>
    public void SetSilently(bool value)
    {
        _suppress = true;
        IsOn = value;
        _suppress = false;
    }
}
