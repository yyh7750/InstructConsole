using System;
using System.Threading;
using System.Threading.Tasks;
using InstructConsole.Models.Simulation;
using InstructConsole.Models.Traffic;

namespace InstructConsole.Services.Core;

/// <summary>
/// 시뮬레이션 오케스트레이터. 원본 핵심 클래스 <c>Instructor</c>(Instructor.hxx/.cxx) 대응.
/// 여러 기능은 각 Instructor.*.cs 부분 파일로 분리되어 있다.
/// </summary>
/// <remarks>
/// 원본 제어 흐름:
/// <list type="number">
///   <item><see cref="Initialize"/> 호출 → 데이터 초기화 + 루프 스레드 시작(원본 타이머 기반 비동기 <c>timeSetEvent</c>).</item>
///   <item>첫 틱에서 <c>InitSystem</c> 1회(Datum/MotionSolver/ExtDevice/InitNetwork). 현재 TODO.</item>
///   <item>매 틱마다 실행 중이면 <c>Run</c>(한 틱), 아니면 일시정지. 종료 시 Pause+Finish.</item>
/// </list>
/// </remarks>
public sealed partial class Instructor : IInstructor
{
    private const double DefaultTimeStepSeconds = 0.2;   // 원본 기본값 0.2초 스텝

    private readonly IMotionSolver? _motionSolver;
    private readonly object _gate = new();   // _instData 읽기/쓰기 동기화(루프 스레드↔UI 간)

    private InstData _instData;
    private TrafficShip[] _trafficShips = Array.Empty<TrafficShip>();
    private int _tugCount;
    private double _brkLoad;
    private double _initBrkLoad = 0.0;   // 초기 단선하중. 이후 최소 하한 기준으로 사용.
    private SimulationStatus _status = SimulationStatus.Idle;
    private CancellationTokenSource? _loopCts;
    private Task? _loopTask;
    private bool _systemInitialized;

    /// <param name="motionSolver">운동 계산기. null이면 운동 계산 없이 시간만 진행.</param>
    public Instructor(IMotionSolver? motionSolver = null)
    {
        _motionSolver = motionSolver;
    }

    public SimulationStatus Status => _status;

    public event EventHandler<SimulationStatus>? StatusChanged;
    public event EventHandler<InstData>? Ticked;

    public void Initialize(InstData initialData)
    {
        if (_status is SimulationStatus.Initializing or SimulationStatus.Running or SimulationStatus.Paused)
            throw new InvalidOperationException("이미 실행 중인 시뮬레이터입니다. Finish() 후 재시작하세요.");

        _instData = initialData;
        _instData.IsRunning = true;
        _instData.IsFinish = false;
        _systemInitialized = false;

        SetStatus(SimulationStatus.Initializing);

        _loopCts = new CancellationTokenSource();
        _loopTask = Task.Run(() => RunLoopAsync(_loopCts.Token));
    }

    public void Pause()
    {
        if (_status == SimulationStatus.Running)
            SetStatus(SimulationStatus.Paused);
    }

    public void Resume()
    {
        if (_status == SimulationStatus.Paused)
            SetStatus(SimulationStatus.Running);
    }

    public void Finish()
    {
        _instData.IsRunning = false;
        _instData.IsFinish = true;
        _instData.PacketId = PacketCode.Stop;

        _loopCts?.Cancel();
        SetStatus(SimulationStatus.Finished);
    }

    public void Dispose()
    {
        _loopCts?.Cancel();
        _loopCts?.Dispose();
        _loopCts = null;
    }

    /// <summary>루프 스레드. 원본 타이머 기반 비동기 함수 <c>TimeProc</c> 대응.</summary>
    private async Task RunLoopAsync(CancellationToken cancellationToken)
    {
        double stepSeconds = _instData.TimeStep > 0 ? _instData.TimeStep : DefaultTimeStepSeconds;
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(stepSeconds));

        try
        {
            while (await timer.WaitForNextTickAsync(cancellationToken).ConfigureAwait(false))
            {
                lock (_gate)
                {
                    if (!_systemInitialized)
                    {
                        InitSystem();
                        _systemInitialized = true;
                        SetStatus(SimulationStatus.Running);
                    }
                    else if (_instData.IsRunning && _status == SimulationStatus.Running)
                    {
                        Run();
                    }
                }
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception)
        {
            Pause();
            Finish();
        }
    }

    /// <summary>첫 틱 1회 초기화. 원본 <c>InitSystem</c>(Datum/MotionSolver/ExtDevice/InitNetwork).</summary>
    private void InitSystem()
    {
        _motionSolver?.Initialize(ref _instData);
        // TODO(추후 구현): Datum 로드, ExtDevice 생성, InitNetwork 네트워크스택.
    }

    /// <summary>매 틱 시뮬레이션 단계. 원본 <c>Run</c> 및 UpdateData.</summary>
    private void Run()
    {
        _motionSolver?.Step(ref _instData);
        // TODO(추후 구현): UpdatePcbData 및 OutputData / SaveReplayData 연동.
        double stepSeconds = _instData.TimeStep > 0 ? _instData.TimeStep : DefaultTimeStepSeconds;
        _instData.SimulationTime += stepSeconds;
        _instData.PacketId++;

        Ticked?.Invoke(this, _instData);
    }

    private void SetStatus(SimulationStatus status)
    {
        if (_status == status) return;
        _status = status;
        StatusChanged?.Invoke(this, status);
    }

    // ─── 배열 안전 접근 헬퍼 (여러 파트 파일에서 공용으로 사용) ─────────────────────────────────
    private static bool   BAt(bool[]?   a, int i) => a is not null && (uint)i < a.Length && a[i];
    private static int    IAt(int[]?    a, int i) => a is not null && (uint)i < a.Length ? a[i] : 0;
    private static byte   YAt(byte[]?   a, int i) => a is not null && (uint)i < a.Length ? a[i] : (byte)0;
    private static double DAt(double[]? a, int i) => a is not null && (uint)i < a.Length ? a[i] : 0.0;
}
