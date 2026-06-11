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

namespace InstructConsole.Services.Dialog;

/// <summary>
/// Instructor 보조 다이얼로그(환경/고장 등) 모달리스 표시 서비스.
/// ViewModel 이 View(Window) 생성에 직접 의존하지 않도록 분리한다(MVVM 경계, 테스트 대역 가능).
/// </summary>
public interface IInstructorDialogService
{
    /// <summary>파랑 설정 다이얼로그를 연다. (원본 <c>OnButtonWave</c>)</summary>
    void ShowWave(EnvironmentViewModel viewModel);

    /// <summary>바람 설정 다이얼로그를 연다. (원본 <c>OnButtonWind</c>)</summary>
    void ShowWind(EnvironmentViewModel viewModel);

    /// <summary>조류 설정 다이얼로그를 연다. (원본 <c>OnButtonCurrent</c>)</summary>
    void ShowCurrent(EnvironmentViewModel viewModel);

    /// <summary>수심 설정 다이얼로그를 연다. (원본 <c>OnButtonDepth</c>)</summary>
    void ShowDepth(EnvironmentViewModel viewModel);

    /// <summary>고장(알람) 주입 다이얼로그를 연다. (원본 <c>OnButtonAlarm</c>)</summary>
    void ShowAlarm(AlarmViewModel viewModel);

    /// <summary>뷰포인트/줌 다이얼로그를 연다. (원본 <c>OnBnClickedBtnView</c>)</summary>
    void ShowView(ViewpointViewModel viewModel);

    /// <summary>자선 특수효과 다이얼로그를 연다. (원본 <c>OnBnClickedBtnEtc</c>)</summary>
    void ShowOwnshipEffects(OwnshipEffectsViewModel viewModel);

    /// <summary>앵커 다이얼로그를 연다. (원본 <c>OnButtonAnchor</c>)</summary>
    void ShowAnchor(AnchorViewModel viewModel);

    /// <summary>자선 포 다이얼로그를 연다. (원본 <c>OnBnClickedCtlButtonGun</c>)</summary>
    void ShowOwnshipGun(OwnshipGunViewModel viewModel);

    /// <summary>자선 등화 다이얼로그를 연다. (원본 <c>OnButtonLight</c>)</summary>
    void ShowLight(LightViewModel viewModel);

    /// <summary>자선 엔진 다이얼로그를 연다. (원본 <c>OnButtonEngine</c>)</summary>
    void ShowEngine(EngineViewModel viewModel);

    /// <summary>예인선 운용 다이얼로그를 연다. (원본 <c>OnButtonTug</c>)</summary>
    void ShowTug(TugViewModel viewModel);

    /// <summary>윈치(계류) 다이얼로그를 연다. (원본 <c>OnButtonWinch</c>)</summary>
    void ShowWinch(WinchViewModel viewModel);

    /// <summary>서치라이트 다이얼로그를 연다. (원본 <c>CSearchLightDlg</c>)</summary>
    void ShowSearchLight(SearchLightViewModel viewModel);

    /// <summary>신호기 설정 다이얼로그를 연다. (원본 <c>CDlgSignalFlag</c>)</summary>
    void ShowSignalFlag(SignalFlagViewModel viewModel);
}
