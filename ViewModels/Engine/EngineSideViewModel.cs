using System;
using CommunityToolkit.Mvvm.ComponentModel;
using InstructConsole.Models.Engine;
using InstructConsole.Services.Core;

namespace InstructConsole.ViewModels.Engine;

/// <summary>
/// 엔진 한쪽(PORT/STBD) ViewModel. 원본 <c>CEngineDlg</c>의 ENG0/ENG1 컨트롤군 참조.
/// 편집 시 <see cref="IInstructor.SetEngine"/>으로 즉시 반영한다(양방향 UI↔엔진).
/// 디젤/터빈 클러치는 양쪽 사이에서 상호 배타적이며 연결 시 엔진 선택을 함께 설정한다(원본 OnEngineCommand).
/// </summary>
public sealed partial class EngineSideViewModel : ObservableObject
{
    private readonly IInstructor _instructor;
    private readonly int _index;
    private bool _loading;

    public EngineSideViewModel(IInstructor instructor, int index)
    {
        _instructor = instructor;
        _index = index;
    }

    // ─── 기능성 플래그(아래 Reload 로 설정) ─────────────────────────────────────────────────────
    [ObservableProperty] private bool _isActive = true;   // STBD는 쌍축일 때만
    [ObservableProperty] private bool _hasDiesel = true;
    [ObservableProperty] private bool _hasTurbine = true;
    [ObservableProperty] private bool _isVSP;
    [ObservableProperty] private bool _isMHC;

    // ─── 편집 필드 ────────────────────────────────────────────────────────────────────────────────
    [ObservableProperty] private bool _clutchDieselConnected;
    [ObservableProperty] private bool _clutchTurbineConnected;
    [ObservableProperty] private bool _startDiesel;
    [ObservableProperty] private bool _startTurbine;
    [ObservableProperty] private bool _semiMode;
    [ObservableProperty] private int _maneuverMode;
    [ObservableProperty] private int _semiDieselRPM;
    [ObservableProperty] private int _semiLongPitch;
    [ObservableProperty] private int _semiTranPitch;
    [ObservableProperty] private int _vspEngSpeed;
    [ObservableProperty] private double _dieselCommand;
    [ObservableProperty] private double _turbineCommand;

    // ─── 상태(읽기 전용 표시) ──────────────────────────────────────────────────────────────────
    [ObservableProperty] private bool _runDiesel;
    [ObservableProperty] private bool _runTurbine;
    [ObservableProperty] private bool _connectedDiesel;
    [ObservableProperty] private bool _connectedTurbine;
    [ObservableProperty] private double _dieselRPM;
    [ObservableProperty] private double _turbineRPM;
    [ObservableProperty] private double _dieselShaft;
    [ObservableProperty] private double _turbineShaft;

    partial void OnClutchDieselConnectedChanged(bool value)
    {
        if (_loading) return;
        if (value)
        {
            SetSilent(() => ClutchTurbineConnected = false);
            _instructor.SetEngine(new EngineCommand(_index)
            {
                ClutchDieselConnect = true,
                ClutchTurbineConnect = false,
                EngineSel = EngineConstants.Diesel,
            });
        }
        else
        {
            _instructor.SetEngine(new EngineCommand(_index) { ClutchDieselConnect = false });
        }
    }

    partial void OnClutchTurbineConnectedChanged(bool value)
    {
        if (_loading) return;
        if (value)
        {
            SetSilent(() => ClutchDieselConnected = false);
            _instructor.SetEngine(new EngineCommand(_index)
            {
                ClutchTurbineConnect = true,
                ClutchDieselConnect = false,
                EngineSel = EngineConstants.Turbine,
            });
        }
        else
        {
            _instructor.SetEngine(new EngineCommand(_index) { ClutchTurbineConnect = false });
        }
    }

    partial void OnStartDieselChanged(bool value) { if (!_loading) _instructor.SetEngine(new EngineCommand(_index) { StartDiesel = value }); }
    partial void OnStartTurbineChanged(bool value) { if (!_loading) _instructor.SetEngine(new EngineCommand(_index) { StartTurbine = value }); }
    partial void OnSemiModeChanged(bool value) { if (!_loading) _instructor.SetEngine(new EngineCommand(_index) { SemiMode = value }); }
    partial void OnManeuverModeChanged(int value) { if (!_loading) _instructor.SetEngine(new EngineCommand(_index) { ManeuverMode = value }); }
    partial void OnSemiDieselRPMChanged(int value) { if (!_loading) _instructor.SetEngine(new EngineCommand(_index) { SemiDieselRPM = (byte)value }); }
    partial void OnSemiLongPitchChanged(int value) { if (!_loading) _instructor.SetEngine(new EngineCommand(_index) { SemiLongPitch = (byte)value }); }
    partial void OnSemiTranPitchChanged(int value) { if (!_loading) _instructor.SetEngine(new EngineCommand(_index) { SemiTranPitch = (byte)value }); }
    partial void OnVspEngSpeedChanged(int value) { if (!_loading) _instructor.SetEngine(new EngineCommand(_index) { VSPEngSpeed = (byte)value }); }
    partial void OnDieselCommandChanged(double value) { if (!_loading) _instructor.SetEngine(new EngineCommand(_index) { DieselCommand = value }); }
    partial void OnTurbineCommandChanged(double value) { if (!_loading) _instructor.SetEngine(new EngineCommand(_index) { TurbineCommand = value }); }

    /// <summary>엔진 상태를 읽어서 표시값과 기능성을 갱신한다(콜백 차단).</summary>
    public void Reload(EngineSideState s, bool isActive, bool hasDiesel, bool hasTurbine, bool isVsp, bool isMhc)
    {
        _loading = true;
        IsActive = isActive; HasDiesel = hasDiesel; HasTurbine = hasTurbine; IsVSP = isVsp; IsMHC = isMhc;

        ClutchDieselConnected = s.ClutchDieselConnected;
        ClutchTurbineConnected = s.ClutchTurbineConnected;
        StartDiesel = s.StartDiesel;
        StartTurbine = s.StartTurbine;
        SemiMode = s.SemiMode;
        ManeuverMode = s.ManeuverMode;
        SemiDieselRPM = s.SemiDieselRPM;
        SemiLongPitch = s.SemiLongPitch;
        SemiTranPitch = s.SemiTranPitch;
        VspEngSpeed = s.VSPEngSpeed;
        DieselCommand = s.DieselCommand;
        TurbineCommand = s.TurbineCommand;

        RunDiesel = s.RunDiesel;
        RunTurbine = s.RunTurbine;
        ConnectedDiesel = s.ConnectedDiesel;
        ConnectedTurbine = s.ConnectedTurbine;
        DieselRPM = s.DieselRPM;
        TurbineRPM = s.TurbineRPM;
        DieselShaft = s.DieselShaft;
        TurbineShaft = s.TurbineShaft;
        _loading = false;
    }

    private void SetSilent(Action action)
    {
        bool prev = _loading;
        _loading = true;
        action();
        _loading = prev;
    }
}
