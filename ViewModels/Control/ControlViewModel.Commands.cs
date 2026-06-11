using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InstructConsole.Models.Operator;
using InstructConsole.Models.Simulation;
using InstructConsole.Services.Marshalling;

namespace InstructConsole.ViewModels.Control;

partial class ControlViewModel
{
    // ── 지령 입력 (슬라이더 → 엔진 SetCommand) ─────────────────
    [ObservableProperty] private double _rudderCommandInput;
    [ObservableProperty] private double _engineCommandInput;
    [ObservableProperty] private double _bowThrusterInput;
    [ObservableProperty] private double _sternThrusterInput;

    partial void OnRudderCommandInputChanged(double value) =>
        _instructor.SetCommand(new OperatorCommand { RudderCommand = value });

    partial void OnEngineCommandInputChanged(double value) =>
        _instructor.SetCommand(new OperatorCommand { EngineCommand = value });

    partial void OnBowThrusterInputChanged(double value) =>
        _instructor.SetCommand(new OperatorCommand { BowThrusterCommand = value });

    partial void OnSternThrusterInputChanged(double value) =>
        _instructor.SetCommand(new OperatorCommand { SternThrusterCommand = value });

    // ── 생명주기 커맨드 (원본 OnButtonStart/Pause/Stop) ─────────
    [RelayCommand(CanExecute = nameof(CanStart))]
    private void Start()
    {
        if (_instructor.Status == SimulationStatus.Paused)
            _instructor.Resume();
        else
            _instructor.Initialize(CreateInitialData());
    }

    private bool CanStart() =>
        Status is SimulationStatus.Idle or SimulationStatus.Paused or SimulationStatus.Finished;

    [RelayCommand(CanExecute = nameof(CanPause))]
    private void Pause() => _instructor.Pause();

    private bool CanPause() => Status == SimulationStatus.Running;

    [RelayCommand(CanExecute = nameof(CanStop))]
    private void Stop() => _instructor.Finish();

    private bool CanStop() => Status is SimulationStatus.Running or SimulationStatus.Paused;

    // ── 다이얼로그 열기 커맨드 ──────────────────────────────────
    private bool CanOpenDialog() => _dialogService is not null;

    [RelayCommand(CanExecute = nameof(CanOpenDialog))]
    private void OpenWave() => _dialogService?.ShowWave(Environment);

    [RelayCommand(CanExecute = nameof(CanOpenDialog))]
    private void OpenWind() => _dialogService?.ShowWind(Environment);

    [RelayCommand(CanExecute = nameof(CanOpenDialog))]
    private void OpenCurrent() => _dialogService?.ShowCurrent(Environment);

    [RelayCommand(CanExecute = nameof(CanOpenDialog))]
    private void OpenDepth() => _dialogService?.ShowDepth(Environment);

    [RelayCommand(CanExecute = nameof(CanOpenDialog))]
    private void OpenAlarm()
    {
        Alarm.Reload();
        _dialogService?.ShowAlarm(Alarm);
    }

    [RelayCommand(CanExecute = nameof(CanOpenDialog))]
    private void OpenView() => _dialogService?.ShowView(Viewpoint);

    [RelayCommand(CanExecute = nameof(CanOpenDialog))]
    private void OpenEtc() => _dialogService?.ShowOwnshipEffects(OwnshipEffects);

    [RelayCommand(CanExecute = nameof(CanOpenDialog))]
    private void OpenAnchor()
    {
        Anchor.Reload();
        _dialogService?.ShowAnchor(Anchor);
    }

    [RelayCommand(CanExecute = nameof(CanOpenDialog))]
    private void OpenGun() => _dialogService?.ShowOwnshipGun(OwnshipGun);

    [RelayCommand(CanExecute = nameof(CanOpenDialog))]
    private void OpenLight()
    {
        Light.Reload();
        _dialogService?.ShowLight(Light);
    }

    [RelayCommand(CanExecute = nameof(CanOpenDialog))]
    private void OpenEngine()
    {
        Engine.Reload();
        _dialogService?.ShowEngine(Engine);
    }

    [RelayCommand(CanExecute = nameof(CanOpenDialog))]
    private void OpenTug()
    {
        Tug.Reload();
        _dialogService?.ShowTug(Tug);
    }

    [RelayCommand(CanExecute = nameof(CanOpenDialog))]
    private void OpenWinch()
    {
        Winch.Reload();
        _dialogService?.ShowWinch(Winch);
    }

    [RelayCommand(CanExecute = nameof(CanOpenDialog))]
    private void OpenSearchLight()
    {
        SearchLight.Reload();
        _dialogService?.ShowSearchLight(SearchLight);
    }

    [RelayCommand(CanExecute = nameof(CanOpenDialog))]
    private void OpenSignalFlag()
    {
        SignalFlag.Reload();
        _dialogService?.ShowSignalFlag(SignalFlag);
    }

    private static InstData CreateInitialData() =>
        StructConverter.FromBytes<InstData>(new byte[StructConverter.SizeOf<InstData>()]);
}
