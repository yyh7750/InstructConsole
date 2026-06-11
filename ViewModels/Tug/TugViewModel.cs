using System.Collections.Generic;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InstructConsole.Models.Traffic;
using InstructConsole.Models.Tug;
using InstructConsole.Services.Core;

namespace InstructConsole.ViewModels.Tug;

/// <summary>
/// 예인선 제어 ViewModel. 원본 <c>CTugDlg</c> 참조. 교통선 스냅샷에서 예인선 선택 및 제어 명령.
/// 명령/방향/추력 변경은 <see cref="IInstructor.SetTug"/>로 반영하고, 목록/상태 갱신은
/// 명령 가용성은 원본 <c>UpdateState</c>의 <c>TUGFLAG_*</c> 상태머신을 그대로 따른다.
/// </summary>
public sealed partial class TugViewModel : ObservableObject
{
    private readonly IInstructor _instructor;
    private bool _loading;

    // Tractor 플래그 원본 m_pTRTugFlag → InstData 레퍼런스(IOS 상태). 인덱스별 보관.
    private readonly Dictionary<int, bool> _tractorFlags = new();

    public TugViewModel(IInstructor instructor)
    {
        _instructor = instructor;
        Reload();
    }

    public ObservableCollection<TugItemViewModel> Tugs { get; } = new();

    /// <summary>목표 위치(초크) 이름 목록.</summary>
    public IReadOnlyList<string> ChockPositions => TugChockPositions.Names;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsTugSelected))]
    private TugItemViewModel? _selectedTug;

    /// <summary>예인선이 선택되어 제어 패널을 활성화할지.</summary>
    public bool IsTugSelected => SelectedTug is not null;

    // ─── 편집 필드 ────────────────────────────────────────────────────────────────────────────────
    [ObservableProperty] private double _direction;   // m_TugDirection
    [ObservableProperty] private double _thrust;       // m_TugThrust
    [ObservableProperty] private int _targetPosition;  // m_wTugPosition (0~21)
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsCounterClockwise))]
    private bool _isClockwise = true;   // 원본 m_iMovingDir 0=CW

    /// <summary>반시계(CCW) → <see cref="IsClockwise"/> 의 반전(라디오 바인딩용).</summary>
    public bool IsCounterClockwise
    {
        get => !IsClockwise;
        set => IsClockwise = !value;
    }

    [ObservableProperty] private bool _tractorType;          // m_pTRFlag (추력 -100~100 적용)

    /// <summary>추력 입력 하한(Tractor=-100, Conventional=0).</summary>
    public double ThrustMin => TractorType ? -100.0 : 0.0;

    // ─── 명령 가용성(원본 UpdateState 상태머신) ─────────────────────────────────────────────────
    [ObservableProperty] private bool _canStart;
    [ObservableProperty] private bool _canQuit;
    [ObservableProperty] private bool _canMoveOnTL;
    [ObservableProperty] private bool _canAlongside;
    [ObservableProperty] private bool _canTow;
    [ObservableProperty] private bool _canMoveToTL;
    [ObservableProperty] private bool _canConnect;
    [ObservableProperty] private bool _canDisconnect;
    [ObservableProperty] private bool _canPush;
    [ObservableProperty] private bool _canPull;
    [ObservableProperty] private bool _canSelectPosition;   // 목표 위치 선택 여부
    [ObservableProperty] private bool _canSelectDirectionTL; // CW/CCW(T.L. 위 방향) 여부
    partial void OnSelectedTugChanged(TugItemViewModel? value)
    {
        _loading = true;
        if (value is not null)
        {
            Direction = value.Direction;
            Thrust = value.Thrust;
            TargetPosition = ClampPosition(GetPosition(value.Index));
            TractorType = _tractorFlags.TryGetValue(value.Index, out bool tr) && tr;
            OnPropertyChanged(nameof(ThrustMin));
        }
        _loading = false;
        Recompute();
    }

    partial void OnTractorTypeChanged(bool value)
    {
        OnPropertyChanged(nameof(ThrustMin));
        if (_loading || SelectedTug is null) return;
        _tractorFlags[SelectedTug.Index] = value;
        // Conventional 전환 시 수동 추력 0으로(원본 OnTrCheck).
        if (!value && Thrust < 0) Thrust = 0;
    }

    partial void OnDirectionChanged(double value)
    {
        if (!_loading && SelectedTug is not null)
            _instructor.SetTug(new TugCommand(SelectedTug.Index) { Direction = value });
    }

    partial void OnThrustChanged(double value)
    {
        if (!_loading && SelectedTug is not null)
            _instructor.SetTug(new TugCommand(SelectedTug.Index) { Thrust = value });
    }

    // ─── 제어 명령(원본 OnTugCommand) ──────────────────────────────────────────────────────────
    [RelayCommand] private void Start() => Send(TugCommandCode.Start, withPosition: true);
    [RelayCommand] private void Quit() => Send(TugCommandCode.Quit);
    [RelayCommand] private void MoveOnTL() => Send(TugCommandCode.MoveOnTL, withPosition: true, withCWDir: true);
    [RelayCommand] private void Alongside() => Send(TugCommandCode.Alongside);
    [RelayCommand] private void Tow() => Send(TugCommandCode.MoveToTow);
    [RelayCommand] private void MoveToTL() => Send(TugCommandCode.MoveToTL);
    [RelayCommand] private void Connect() => Send(TugCommandCode.Connect);
    [RelayCommand] private void Disconnect() => Send(TugCommandCode.Disconnect);
    [RelayCommand] private void Push() => Send(TugCommandCode.Push);
    [RelayCommand] private void Pull() => Send(TugCommandCode.Pull);

    private void Send(TugCommandCode code, bool withPosition = false, bool withCWDir = false)
    {
        if (SelectedTug is null) return;
        var cmd = new TugCommand(SelectedTug.Index)
        {
            Command = code,
            Position = withPosition ? TargetPosition : null,
            CWDir = withCWDir ? IsClockwise : null,
        };
        _instructor.SetTug(cmd);
        Reload();
    }

    /// <summary>교통선 스냅샷에서 예인선을 추려 리스트 상태로 갱신한다(선택 유지).</summary>
    public void Reload()
    {
        TrafficSnapshot snapshot = _instructor.GetTrafficSnapshot();
        IReadOnlyList<TrafficShip> ships = snapshot.Ships;

        int selectedIndex = SelectedTug?.Index ?? -1;

        for (int i = 0; i < snapshot.Count && i < ships.Count; i++)
        {
            TrafficShip ship = ships[i];
            if (ship.ShipType != (ushort)TrafficShipType.Tug) continue;
            TugItemViewModel item = FindOrAdd(i, ship.ShipName);
            item.Flag = ship.TugFlag;
            item.State = StateText(ship.TugFlag);
            item.Thrust = ship.TugThrust;
            item.Direction = ship.TugDirection;
            item.PositionText = PositionName(ship.TugPosition);
        }

        if (SelectedTug is null && Tugs.Count > 0)
        {
            SelectedTug = Tugs[0];
        }
        else if (selectedIndex >= 0)
        {
            Recompute();
        }
    }

    private TugItemViewModel FindOrAdd(int index, string name)
    {
        foreach (TugItemViewModel t in Tugs)
        {
            if (t.Index == index) return t;
        }
        var created = new TugItemViewModel(index, name);
        Tugs.Add(created);
        return created;
    }

    private int GetPosition(int index)
    {
        IReadOnlyList<TrafficShip> ships = _instructor.GetTrafficSnapshot().Ships;
        return (uint)index < ships.Count ? ships[index].TugPosition : 0;
    }

    /// <summary>원본 <c>UpdateState</c>의 명령 가용성 상태머신.</summary>
    private void Recompute()
    {
        var flag = (TugStateFlag)(SelectedTug?.Flag ?? 0);

        bool start = false, quit = false, moveOnTL = false, alongside = false, tow = false;
        bool moveToTL = false, connect = false, disconnect = false, push = false, pull = false, targetPos = false;

        if (flag == TugStateFlag.None)
        {
            start = true;
            targetPos = true;
        }
        else if (flag.HasFlag(TugStateFlag.Wait))
        {
            if (!flag.HasFlag(TugStateFlag.Alongside)) alongside = true;
            if (!flag.HasFlag(TugStateFlag.Push)) push = true;
            if (flag.HasFlag(TugStateFlag.Connect))
            {
                if (!flag.HasFlag(TugStateFlag.Tow)) tow = true;
                if (!flag.HasFlag(TugStateFlag.Pull)) pull = true;
                if (flag.HasFlag(TugStateFlag.Alongside)) disconnect = true;
            }
            else
            {
                quit = true;
                if (flag.HasFlag(TugStateFlag.TL)) { moveOnTL = true; targetPos = true; }
                else { moveToTL = true; }
                if (flag.HasFlag(TugStateFlag.Alongside)) connect = true;
            }
        }

        CanStart = start;
        CanQuit = quit;
        CanMoveOnTL = moveOnTL;
        CanAlongside = alongside;
        CanTow = tow;
        CanMoveToTL = moveToTL;
        CanConnect = connect;
        CanDisconnect = disconnect;
        CanPush = push;
        CanPull = pull;
        CanSelectPosition = targetPos;
        CanSelectDirectionTL = flag.HasFlag(TugStateFlag.TL);
    }

    private static int ClampPosition(int pos) =>
        pos < 0 ? 0 : pos >= TugChockPositions.Count ? TugChockPositions.Count - 1 : pos;

    private static string PositionName(int pos) =>
        (uint)pos < TugChockPositions.Count ? TugChockPositions.Names[pos] : string.Empty;

    private static string StateText(ushort rawFlag)
    {
        var flag = (TugStateFlag)rawFlag;
        if (flag == TugStateFlag.None) return "INIT";
        if (flag.HasFlag(TugStateFlag.Run)) return "MOVE";
        if (flag.HasFlag(TugStateFlag.Push)) return "PUSH";
        if (flag.HasFlag(TugStateFlag.Pull)) return "PULL";
        return "WAIT";
    }
}
