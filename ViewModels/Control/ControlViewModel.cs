using System;
using System.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using InstructConsole.Models.Simulation;
using InstructConsole.Models.Traffic;
using InstructConsole.Services.Core;
using InstructConsole.Services.Dialog;
using InstructConsole.Services.Scenario;
using InstructConsole.ViewModels.Alarm;
using InstructConsole.ViewModels.Anchor;
using InstructConsole.ViewModels.Effects;
using InstructConsole.ViewModels.Engine;
using InstructConsole.ViewModels.Environment;
using InstructConsole.ViewModels.Gun;
using InstructConsole.ViewModels.Light;
using InstructConsole.ViewModels.SearchLight;
using InstructConsole.ViewModels.SignalFlag;
using InstructConsole.ViewModels.Traffic;
using InstructConsole.ViewModels.Tug;
using InstructConsole.ViewModels.Viewpoint;
using InstructConsole.ViewModels.Winch;

namespace InstructConsole.ViewModels.Control;

/// <summary>
/// 메인 컨트롤 패널 ViewModel. 원본 핵심 다이얼로그 <c>CControlDlg</c>의 WPF 이식.
/// 여러 기능은 ControlViewModel.*.cs 파트 파일로 분리되어 있다.
/// </summary>
public sealed partial class ControlViewModel : ObservableObject
{
    private readonly IInstructor _instructor;
    private readonly IInstructorDialogService? _dialogService;
    private readonly IScenarioLoader? _scenarioLoader;
    private readonly SynchronizationContext? _uiContext;

    // ─── 서브 ViewModel ────────────────────────────────────────────────────────────────────────
    public TrafficListViewModel  Traffic        { get; } = new();
    public EnvironmentViewModel  Environment    { get; }
    public AlarmViewModel        Alarm          { get; }
    public ViewpointViewModel    Viewpoint      { get; }
    public OwnshipEffectsViewModel OwnshipEffects { get; }
    public AnchorViewModel       Anchor         { get; }
    public OwnshipGunViewModel   OwnshipGun     { get; }
    public LightViewModel        Light          { get; }
    public EngineViewModel       Engine         { get; }
    public TugViewModel          Tug            { get; }
    public WinchViewModel        Winch          { get; }
    public SearchLightViewModel  SearchLight    { get; }
    public SignalFlagViewModel   SignalFlag     { get; }

    public ControlViewModel(
        IInstructor instructor,
        IInstructorDialogService? dialogService = null,
        IScenarioLoader? scenarioLoader = null)
    {
        _instructor    = instructor;
        _dialogService = dialogService;
        _scenarioLoader = scenarioLoader;
        _uiContext     = SynchronizationContext.Current;

        Environment    = new EnvironmentViewModel(instructor);
        Alarm          = new AlarmViewModel(instructor);
        Viewpoint      = new ViewpointViewModel(instructor);
        OwnshipEffects = new OwnshipEffectsViewModel(instructor);
        Anchor         = new AnchorViewModel(instructor);
        OwnshipGun     = new OwnshipGunViewModel(instructor);
        Light          = new LightViewModel(instructor);
        Engine         = new EngineViewModel(instructor);
        Tug            = new TugViewModel(instructor);
        Winch          = new WinchViewModel(instructor);
        SearchLight    = new SearchLightViewModel(instructor);
        SignalFlag     = new SignalFlagViewModel(instructor);

        _instructor.StatusChanged += OnStatusChanged;
        _instructor.Ticked        += OnTicked;

        Status = _instructor.Status;
    }

    // ─── 실행 상태 ──────────────────────────────────────────────────────────────────────────────
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StatusText))]
    [NotifyCanExecuteChangedFor(nameof(StartCommand))]
    [NotifyCanExecuteChangedFor(nameof(PauseCommand))]
    [NotifyCanExecuteChangedFor(nameof(StopCommand))]
    private SimulationStatus _status;

    public string StatusText => Status switch
    {
        SimulationStatus.Idle        => "대기",
        SimulationStatus.Initializing => "초기화 중",
        SimulationStatus.Running     => "실행 중",
        SimulationStatus.Paused      => "일시정지",
        SimulationStatus.Finished    => "종료",
        _                            => Status.ToString(),
    };

    // ─── 이벤트 핸들러(UI 스레드 마샬링) ────────────────────────────────────────────────────────
    private void OnStatusChanged(object? sender, SimulationStatus status) =>
        RunOnUi(() => Status = status);

    private void OnTicked(object? sender, InstData data) =>
        RunOnUi(() =>
        {
            ApplyTelemetry(in data);

            TrafficSnapshot snapshot = _instructor.GetTrafficSnapshot();
            Traffic.UpdateTrafficList(snapshot.Ships, snapshot.Count, snapshot.TugCount);
        });

    private void RunOnUi(Action action)
    {
        if (_uiContext is null) action();
        else _uiContext.Post(_ => action(), null);
    }
}
