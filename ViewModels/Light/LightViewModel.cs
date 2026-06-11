using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InstructConsole.Models.Light;
using InstructConsole.Services.Core;

namespace InstructConsole.ViewModels.Light;

/// <summary>
/// 자선 등화 ViewModel. 원본 <c>CLightDlg</c>(자선) 참조.
/// 엔진 현재 상태를 읽고(<see cref="Reload"/>), 토글 시 <see cref="IInstructor.SetLight"/>로 즉시 반영한다.
/// 원본의 전체 토글(항행등 0~4 + Morse 5/6, 신호등1 0~2, 신호등2 0~2/5~7)을 출력한다.
/// </summary>
public sealed partial class LightViewModel : ObservableObject
{
    private readonly IInstructor _instructor;
    private bool _loading;

    // 원본 InstructConsole.rc (IDD_LIGHT) 기준 컨트롤 레이블.
    private static readonly (int Index, string Caption)[] NavDefs =
    {
        (0, "Fore Mast Light"), (1, "Aft Mast Light"), (2, "Stern Light"),
        (3, "STBD Light"), (4, "PORT Light"),
        (5, "PORT Morse"), (6, "STBD Morse"),
    };

    private static readonly (int Index, string Caption)[] Sig1Defs =
    {
        (0, "Fore Anchor Light"), (1, "Aft Anchor Light"), (2, "Steering Light"),
    };

    private static readonly (int Index, string Caption)[] Sig2Defs =
    {
        (0, "Towing Light(Yellow)"), (1, "Towing Light(White1)"), (2, "Towing Light(White2)"),
        (5, "Light(Red)"), (6, "Light(Red, Flicker)"), (7, "Light(White)"),
    };

    public LightViewModel(IInstructor instructor)
    {
        _instructor = instructor;

        Nav = Build(LightGroup.Nav, NavDefs);
        Sig1 = Build(LightGroup.Sig1, Sig1Defs);
        Sig2 = Build(LightGroup.Sig2, Sig2Defs);

        Reload();
    }

    /// <summary>항행등(m_bLightNav).</summary>
    public ObservableCollection<LightToggleViewModel> Nav { get; }

    /// <summary>신호등 1 (m_bLightSig1).</summary>
    public ObservableCollection<LightToggleViewModel> Sig1 { get; }

    /// <summary>신호등 2 (m_bLightSig2).</summary>
    public ObservableCollection<LightToggleViewModel> Sig2 { get; }

    private ObservableCollection<LightToggleViewModel> Build(LightGroup group, (int Index, string Caption)[] defs)
    {
        var list = new ObservableCollection<LightToggleViewModel>();
        foreach ((int index, string caption) in defs)
        {
            list.Add(new LightToggleViewModel(group, index, caption, OnToggleChanged));
        }
        return list;
    }

    private void OnToggleChanged(LightToggleViewModel item)
    {
        if (_loading) return;

        // 원본 OnButtonClicked: 신호등2 중 5/6(적색/적색점멸)은 상호 배타.
        if (item.Group == LightGroup.Sig2 && item.IsOn)
        {
            if (item.Index == 5) SetSig2(6, false);
            else if (item.Index == 6) SetSig2(5, false);
        }

        _instructor.SetLight(new LightCommand(item.Group, item.Index) { On = item.IsOn });
    }

    private void SetSig2(int index, bool on)
    {
        foreach (LightToggleViewModel t in Sig2)
        {
            if (t.Index == index)
            {
                t.SetSilently(on);
                _instructor.SetLight(new LightCommand(LightGroup.Sig2, index) { On = on });
            }
        }
    }

    /// <summary>원본 OnLightAll: 항행등 0~4, 신호등1 0~2, 신호등2 0~2/5~7 일괄 점소등.</summary>
    [RelayCommand]
    private void ToggleAll()
    {
        bool target = !IsAllVisibleOn();
        Apply(Nav, new[] { 0, 1, 2, 3, 4 }, target);
        Apply(Sig1, new[] { 0, 1, 2 }, target);
        Apply(Sig2, new[] { 0, 1, 2, 5, 6, 7 }, target);
    }

    private bool IsAllVisibleOn()
    {
        foreach (LightToggleViewModel t in Nav) if (t.Index <= 4 && !t.IsOn) return false;
        foreach (LightToggleViewModel t in Sig1) if (!t.IsOn) return false;
        foreach (LightToggleViewModel t in Sig2) if (!t.IsOn) return false;
        return true;
    }

    private void Apply(ObservableCollection<LightToggleViewModel> group, int[] indices, bool on)
    {
        foreach (LightToggleViewModel t in group)
        {
            if (Array.IndexOf(indices, t.Index) >= 0)
            {
                t.SetSilently(on);
                _instructor.SetLight(new LightCommand(t.Group, t.Index) { On = on });
            }
        }
    }

    /// <summary>엔진에서 현재 등화 상태를 읽어서 표시값을 갱신한다.</summary>
    public void Reload()
    {
        LightState s = _instructor.GetLightState();
        _loading = true;
        foreach (LightToggleViewModel t in Nav) t.SetSilently(Read(s.Nav, t.Index));
        foreach (LightToggleViewModel t in Sig1) t.SetSilently(Read(s.Sig1, t.Index));
        foreach (LightToggleViewModel t in Sig2) t.SetSilently(Read(s.Sig2, t.Index));
        _loading = false;
    }

    private static bool Read(bool[] array, int index) =>
        index >= 0 && index < array.Length && array[index];
}
