using System;
using System.Collections.Generic;
using System.Windows;
using InstructConsole.Services.Dialog;
using InstructConsole.ViewModels.Alarm;
using InstructConsole.ViewModels.Anchor;
using InstructConsole.ViewModels.Effects;
using InstructConsole.ViewModels.Engine;
using InstructConsole.ViewModels.Environment;
using InstructConsole.ViewModels.Gun;
using InstructConsole.ViewModels.Light;
using InstructConsole.ViewModels.Tug;
using InstructConsole.ViewModels.Viewpoint;
using InstructConsole.ViewModels.SearchLight;
using InstructConsole.ViewModels.SignalFlag;
using InstructConsole.ViewModels.Winch;

namespace InstructConsole.Views.Dialogs;

/// <summary>
/// <see cref="IInstructorDialogService"/> 의 WPF 구현. 종류별로 모달리스 창을 하나만 유지한다
/// (이미 열려 있으면 활성화 — 원본의 "기존 창 파괴 후 재생성" 의도를 단순화).
/// </summary>
public sealed class InstructorDialogService : IInstructorDialogService
{
    private readonly Window _owner;
    private readonly Dictionary<Type, Window> _open = new();

    public InstructorDialogService(Window owner)
    {
        _owner = owner;
    }

    public void ShowWave(EnvironmentViewModel viewModel) => Show<WaveDialog>(viewModel);
    public void ShowWind(EnvironmentViewModel viewModel) => Show<WindDialog>(viewModel);
    public void ShowCurrent(EnvironmentViewModel viewModel) => Show<CurrentDialog>(viewModel);
    public void ShowDepth(EnvironmentViewModel viewModel) => Show<DepthDialog>(viewModel);
    public void ShowAlarm(AlarmViewModel viewModel) => Show<AlarmDialog>(viewModel);
    public void ShowView(ViewpointViewModel viewModel) => Show<ViewDialog>(viewModel);
    public void ShowOwnshipEffects(OwnshipEffectsViewModel viewModel) => Show<EtcDialog>(viewModel);
    public void ShowAnchor(AnchorViewModel viewModel) => Show<AnchorDialog>(viewModel);
    public void ShowOwnshipGun(OwnshipGunViewModel viewModel) => Show<GunDialog>(viewModel);
    public void ShowLight(LightViewModel viewModel) => Show<LightDialog>(viewModel);
    public void ShowEngine(EngineViewModel viewModel) => Show<EngineDialog>(viewModel);
    public void ShowTug(TugViewModel viewModel) => Show<TugDialog>(viewModel);
    public void ShowWinch(WinchViewModel viewModel) => Show<WinchDialog>(viewModel);
    public void ShowSearchLight(SearchLightViewModel viewModel) => Show<SearchLightDialog>(viewModel);
    public void ShowSignalFlag(SignalFlagViewModel viewModel) => Show<SignalFlagDialog>(viewModel);

    private void Show<TWindow>(object viewModel) where TWindow : Window, new()
    {
        if (_open.TryGetValue(typeof(TWindow), out Window? existing))
        {
            existing.Activate();
            return;
        }

        var window = new TWindow
        {
            Owner = _owner,
            DataContext = viewModel,
        };
        _open[typeof(TWindow)] = window;
        window.Closed += (_, _) => _open.Remove(typeof(TWindow));
        window.Show();
    }
}
