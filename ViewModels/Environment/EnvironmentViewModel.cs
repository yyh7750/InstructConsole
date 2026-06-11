using CommunityToolkit.Mvvm.ComponentModel;
using InstructConsole.Models.Environment;
using InstructConsole.Services.Core;

namespace InstructConsole.ViewModels.Environment;

/// <summary>
/// 환경(파랑/바람/조류) 설정 ViewModel. 원본 <c>CWaveDlg</c>/<c>CWindDlg</c>/<c>CCurrentDlg</c> 참조.
/// </summary>
/// <remarks>
/// 모든 설정값은 즉전달(양방향 UI↔엔진)으로, 편집 시 <see cref="IInstructor.SetEnvironment"/>로
/// InstData의 Cmd 필드에 즉시 반영한다(원본 모달리스 다이얼로그가 OK 버튼으로 직접 기록하던 동작).
/// </remarks>
public sealed partial class EnvironmentViewModel : ObservableObject
{
    private readonly IInstructor _instructor;

    public EnvironmentViewModel(IInstructor instructor)
    {
        _instructor = instructor;
    }

    // ─── 파랑(Wave) ──────────────────────────────────────────────────────────────────────────────
    [ObservableProperty] private double _waveHeight;   // m_CmdWaveHeight [m]
    [ObservableProperty] private double _waveDir;      // m_CmdWaveDir [deg]
    [ObservableProperty] private bool _instructWave;   // m_bInstructWave

    partial void OnWaveHeightChanged(double value) =>
        _instructor.SetEnvironment(new EnvironmentCommand { WaveHeight = value });

    partial void OnWaveDirChanged(double value) =>
        _instructor.SetEnvironment(new EnvironmentCommand { WaveDir = value });

    partial void OnInstructWaveChanged(bool value) =>
        _instructor.SetEnvironment(new EnvironmentCommand { InstructWave = value });

    // ─── 바람(Wind) ──────────────────────────────────────────────────────────────────────────────
    [ObservableProperty] private double _windSpeed;    // m_CmdWindSpeed [m/sec]
    [ObservableProperty] private double _windDir;      // m_CmdWindDir [deg]
    [ObservableProperty] private bool _instructWind;   // m_bInstructWind
    [ObservableProperty] private bool _windNoise;      // m_bWindNoise

    partial void OnWindSpeedChanged(double value) =>
        _instructor.SetEnvironment(new EnvironmentCommand { WindSpeed = value });

    partial void OnWindDirChanged(double value) =>
        _instructor.SetEnvironment(new EnvironmentCommand { WindDir = value });

    partial void OnInstructWindChanged(bool value) =>
        _instructor.SetEnvironment(new EnvironmentCommand { InstructWind = value });

    partial void OnWindNoiseChanged(bool value) =>
        _instructor.SetEnvironment(new EnvironmentCommand { WindNoise = value });

    // ─── 조류(Current) ────────────────────────────────────────────────────────────────────────────
    [ObservableProperty] private double _currentSpeed;   // m_CmdCurrentSpeed [m/sec]
    [ObservableProperty] private double _currentDir;     // m_CmdCurrentDir [deg]
    [ObservableProperty] private double _currentHeight;  // m_CmdCurrentHeight [m]
    [ObservableProperty] private bool _instructCurrent;  // m_bInstructCurrent

    partial void OnCurrentSpeedChanged(double value) =>
        _instructor.SetEnvironment(new EnvironmentCommand { CurrentSpeed = value });

    partial void OnCurrentDirChanged(double value) =>
        _instructor.SetEnvironment(new EnvironmentCommand { CurrentDir = value });

    partial void OnCurrentHeightChanged(double value) =>
        _instructor.SetEnvironment(new EnvironmentCommand { CurrentHeight = value });

    partial void OnInstructCurrentChanged(bool value) =>
        _instructor.SetEnvironment(new EnvironmentCommand { InstructCurrent = value });

    // ─── 수심(Depth) ──────────────────────────────────────────────────────────────────────────────
    [ObservableProperty] private double _waterDepth;     // m_CmdWaterDepth [m]
    [ObservableProperty] private bool _instructDepth;    // m_bInstructDepth

    partial void OnWaterDepthChanged(double value) =>
        _instructor.SetEnvironment(new EnvironmentCommand { WaterDepth = value });

    partial void OnInstructDepthChanged(bool value) =>
        _instructor.SetEnvironment(new EnvironmentCommand { InstructDepth = value });
}
