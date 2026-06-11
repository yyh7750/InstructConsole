using System;
using System.Collections.Generic;
using InstructConsole.Models.Alarm;
using InstructConsole.Models.Anchor;
using InstructConsole.Models.Engine;
using InstructConsole.Models.Environment;
using InstructConsole.Models.Gun;
using InstructConsole.Models.Light;
using InstructConsole.Models.Operator;
using InstructConsole.Models.OwnShip;
using InstructConsole.Models.Simulation;
using InstructConsole.Models.Traffic;
using InstructConsole.Models.Tug;
using InstructConsole.Models.Viewpoint;
using InstructConsole.Models.SearchLight;
using InstructConsole.Models.SignalFlag;
using InstructConsole.Models.Winch;

namespace InstructConsole.Services.Core;

/// <summary>
/// 시뮬레이션 오케스트레이터. 원본 핵심 클래스 <c>Instructor</c> WPF 대응.
/// 생명주기(초기화/일시정지/재개/종료)와 루프 시뮬레이션 스레드를 관리한다.
/// </summary>
public interface IInstructor : IDisposable
{
    /// <summary>현재 실행 상태.</summary>
    SimulationStatus Status { get; }

    /// <summary>상태 변이 시 발생.</summary>
    event EventHandler<SimulationStatus>? StatusChanged;

    /// <summary>매 시뮬레이션 틱 완료 후 현재 <see cref="InstData"/> 스냅샷을 인자로 발생(알림 전용).</summary>
    event EventHandler<InstData>? Ticked;

    /// <summary>초기 데이터로 시뮬레이션 초기화하고 루프 스레드를 시작한다. (원본 <c>Initialize</c>)</summary>
    void Initialize(InstData initialData);

    /// <summary>일시 정지. (원본 <c>Pause</c>)</summary>
    void Pause();

    /// <summary>재개.</summary>
    void Resume();

    /// <summary>종료 및 정리. (원본 <c>Finish</c>)</summary>
    void Finish();

    /// <summary>조종(전진/후진/타각) 지시를 받아 <see cref="InstData"/> 에 반영한다(스레드 안전).</summary>
    void SetCommand(OperatorCommand command);

    /// <summary>환경(파랑/바람/조류) 설정 지시를 받아 <see cref="InstData"/> 에 반영한다(스레드 안전).</summary>
    void SetEnvironment(EnvironmentCommand command);

    /// <summary>교통선 목록과 예인선 수를 설정한다(스냅샷으로 보관/계산기가 갱신). 이후 <paramref name="tugCount"/>만큼이 예인선임.</summary>
    void SetTrafficShips(IReadOnlyList<TrafficShip> ships, int tugCount);

    /// <summary>현재 교통선 스냅샷을 스레드 안전 복사본으로 반환.</summary>
    TrafficSnapshot GetTrafficSnapshot();

    /// <summary>고장(알람) 주입 상태를 받아 <see cref="InstData"/> 에 반영한다(스레드 안전).</summary>
    void SetFaults(FaultState faults);

    /// <summary>현재 고장(알람) 상태를 반환한다(스레드 안전).</summary>
    FaultState GetFaults();

    /// <summary>시점/카메라 지시를 받아 <see cref="InstData"/> 에 반영한다(스레드 안전).</summary>
    void SetView(ViewCommand command);

    /// <summary>자선 특수 효과 지시를 받아 <see cref="InstData"/> 에 반영한다(스레드 안전).</summary>
    void SetOwnshipEffects(OwnshipEffectsCommand command);

    /// <summary>닻줄 지시를 받아 <see cref="InstData"/> 에 반영한다(스레드 안전).</summary>
    void SetAnchor(AnchorCommand command);

    /// <summary>현재 닻줄 상태를 반환한다(스레드 안전).</summary>
    AnchorState GetAnchorState();

    /// <summary>자선 함포 지시를 받아 <see cref="InstData"/> 에 반영한다(스레드 안전).</summary>
    void SetOwnshipGun(GunCommand command);

    /// <summary>자선 등화 지시를 받아 <see cref="InstData"/> 에 반영한다(스레드 안전).</summary>
    void SetLight(LightCommand command);

    /// <summary>현재 자선 등화 상태를 반환한다(스레드 안전).</summary>
    LightState GetLightState();

    /// <summary>자선 추진 지시(제어 신호)를 받아 <see cref="InstData"/> 에 반영한다(스레드 안전).</summary>
    void SetEngine(EngineCommand command);

    /// <summary>현재 자선 추진 상태를 반환한다(스레드 안전).</summary>
    EngineState GetEngineState();

    /// <summary>예인선 제어 지시를 받아 교통선 목록에 반영한다(스레드 안전). 현재 상태는 <see cref="GetTrafficSnapshot"/> 로 반환.</summary>
    void SetTug(TugCommand command);

    /// <summary>계류(윈치) 지시를 받아 <see cref="InstData"/> 에 반영한다(스레드 안전).</summary>
    void SetWinch(WinchCommand command);

    /// <summary>현재 계류(윈치) 상태를 반환한다(스레드 안전).</summary>
    WinchState GetWinchState();

    /// <summary>윈치의 단선하중을 설정한다(스레드 안전).</summary>
    void SetBreakingLoad(double value);

    /// <summary>탐조등화 지시를 받아 <see cref="InstData"/> 에 반영한다(스레드 안전).</summary>
    void SetSearchLight(SearchLightCommand command);

    /// <summary>현재 탐조등화 상태를 반환한다(스레드 안전).</summary>
    SearchLightState GetSearchLightState();

    /// <summary>신호기 설정 지시를 받아 <see cref="InstData"/> 에 반영한다(스레드 안전).</summary>
    void SetSignalFlag(SignalFlagCommand command);

    /// <summary>현재 신호기 상태를 반환한다(스레드 안전).</summary>
    SignalFlagState GetSignalFlagState();
}
