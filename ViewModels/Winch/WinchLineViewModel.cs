using System;
using CommunityToolkit.Mvvm.ComponentModel;
using InstructConsole.Models.Tug;
using InstructConsole.Models.Winch;
using InstructConsole.Services.Core;

namespace InstructConsole.ViewModels.Winch;

/// <summary>
/// 초크 한 곳의 계류줄(윈치) ViewModel. 원본 <c>CWinchDlg</c> 참조.
/// 값 변경은 콜백으로 <see cref="WinchCommand"/>를 적용한다.
/// 초크 위치 이름은 예인선과 동일한 <see cref="TugChockPositions"/>(NO_CHOCK=22)를 사용한다.
/// </summary>
public sealed partial class WinchLineViewModel : ObservableObject
{
    private readonly int _chock;
    private readonly Action<WinchCommand> _apply;
    private bool _loading;

    public WinchLineViewModel(int chock, Action<WinchCommand> apply)
    {
        _chock = chock;
        _apply = apply;
    }

    public int Chock => _chock;

    public string ChockName =>
        (uint)_chock < TugChockPositions.Count ? TugChockPositions.Names[_chock] : _chock.ToString();

    [ObservableProperty] private bool _canConnect = true;
    [ObservableProperty] private bool _connected;
    [ObservableProperty] private int _bollardId;
    [ObservableProperty] private int _command;
    [ObservableProperty] private double _tension;

    partial void OnConnectedChanged(bool value)
    {
        if (_loading) return;
        // 원본 OnWinchConnect: 연결 시 현재 볼라드 명령/장력을 함께 반영.
        _apply(value
            ? new WinchCommand(_chock) { Connected = true, BollardId = BollardId, Command = Command, Tension = Tension }
            : new WinchCommand(_chock) { Connected = false });
    }

    partial void OnBollardIdChanged(int value)
    {
        if (!_loading) _apply(new WinchCommand(_chock) { BollardId = value });
    }

    partial void OnCommandChanged(int value)
    {
        if (!_loading) _apply(new WinchCommand(_chock) { Command = value });
    }

    partial void OnTensionChanged(double value)
    {
        if (!_loading) _apply(new WinchCommand(_chock) { Tension = value });
    }

    /// <summary>상태를 읽어서 표시값을 갱신한다(콜백 차단).</summary>
    public void Load(WinchLineState s)
    {
        _loading = true;
        CanConnect = s.CanConnect;
        Connected = s.Connected;
        BollardId = s.BollardId;
        Command = s.Command;
        Tension = s.Tension;
        _loading = false;
    }
}
