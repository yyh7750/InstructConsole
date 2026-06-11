using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using InstructConsole.Models.Alarm;
using InstructConsole.Services.Core;

namespace InstructConsole.ViewModels.Alarm;

/// <summary>
/// 고장(알람) 주입 ViewModel. 원본 <c>CAlarmDlg</c> 참조.
/// </summary>
/// <remarks>
/// 생성 시 엔진의 현재 고장 상태를 읽어서 표시하고(<see cref="Reload"/>), 값이 바뀌면
/// 전체 <see cref="FaultState"/>를 <see cref="IInstructor.SetFaults"/>로 즉시 반영한다
/// (원본은 모달 OK 시 일괄 적용 → 모달리스 즉시 적용으로 단순화).
/// </remarks>
public sealed partial class AlarmViewModel : ObservableObject
{
    private readonly IInstructor _instructor;
    private bool _loading;

    public AlarmViewModel(IInstructor instructor)
    {
        _instructor = instructor;
        Reload();
    }

    // ─── 알람 ─────────────────────────────────────────────────────────────────────────────────────
    [ObservableProperty] private bool _alarm0;
    [ObservableProperty] private bool _alarm1;
    [ObservableProperty] private bool _alarm2;
    [ObservableProperty] private bool _alarm3;
    [ObservableProperty] private bool _alarm4;
    [ObservableProperty] private bool _alarm5;

    // ─── 추진 고장 ─────────────────────────────────────────────────────────────────────────────
    [ObservableProperty] private bool _failDieselPort;
    [ObservableProperty] private bool _failDieselStbd;
    [ObservableProperty] private bool _failTurbinePort;
    [ObservableProperty] private bool _failTurbineStbd;
    [ObservableProperty] private bool _failCPPPort;
    [ObservableProperty] private bool _failCPPStbd;

    // ─── 조타 고장 ─────────────────────────────────────────────────────────────────────────────
    [ObservableProperty] private bool _failMainPump;
    [ObservableProperty] private bool _failSubPump;
    [ObservableProperty] private bool _failWheel;

    // ─── 항해 고장 ─────────────────────────────────────────────────────────────────────────────
    [ObservableProperty] private bool _failGyro;
    [ObservableProperty] private bool _failGyroAbnormal;
    [ObservableProperty] private bool _failRadar;
    [ObservableProperty] private bool _failGPS;
    [ObservableProperty] private bool _failLOG;
    [ObservableProperty] private bool _failEcho;

    /// <summary>엔진에서 현재 고장 상태를 읽어서 표시값을 갱신한다.</summary>
    public void Reload()
    {
        FaultState f = _instructor.GetFaults();
        _loading = true;
        Alarm0 = f.Alarm0; Alarm1 = f.Alarm1; Alarm2 = f.Alarm2;
        Alarm3 = f.Alarm3; Alarm4 = f.Alarm4; Alarm5 = f.Alarm5;
        FailDieselPort = f.FailDieselPort; FailDieselStbd = f.FailDieselStbd;
        FailTurbinePort = f.FailTurbinePort; FailTurbineStbd = f.FailTurbineStbd;
        FailCPPPort = f.FailCPPPort; FailCPPStbd = f.FailCPPStbd;
        FailMainPump = f.FailMainPump; FailSubPump = f.FailSubPump; FailWheel = f.FailWheel;
        FailGyro = f.FailGyro; FailGyroAbnormal = f.FailGyroAbnormal;
        FailRadar = f.FailRadar; FailGPS = f.FailGPS; FailLOG = f.FailLOG; FailEcho = f.FailEcho;
        _loading = false;
    }

    /// <summary>현재 표시값 전체를 엔진에 반영한다.</summary>
    private void Apply()
    {
        _instructor.SetFaults(new FaultState
        {
            Alarm0 = Alarm0, Alarm1 = Alarm1, Alarm2 = Alarm2,
            Alarm3 = Alarm3, Alarm4 = Alarm4, Alarm5 = Alarm5,
            FailDieselPort = FailDieselPort, FailDieselStbd = FailDieselStbd,
            FailTurbinePort = FailTurbinePort, FailTurbineStbd = FailTurbineStbd,
            FailCPPPort = FailCPPPort, FailCPPStbd = FailCPPStbd,
            FailMainPump = FailMainPump, FailSubPump = FailSubPump, FailWheel = FailWheel,
            FailGyro = FailGyro, FailGyroAbnormal = FailGyroAbnormal,
            FailRadar = FailRadar, FailGPS = FailGPS, FailLOG = FailLOG, FailEcho = FailEcho,
        });
    }

    protected override void OnPropertyChanged(PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        if (!_loading)
        {
            Apply();   // 어떤 항목이든 바뀌면 전체 상태를 즉시 적용
        }
    }
}
