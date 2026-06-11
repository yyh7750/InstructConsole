using CommunityToolkit.Mvvm.ComponentModel;
using InstructConsole.Models.Anchor;
using InstructConsole.Models.Common;
using InstructConsole.Services.Core;

namespace InstructConsole.ViewModels.Anchor;

/// <summary>
/// 앵커 제어 ViewModel. 원본 <c>CAnchorDlg</c> 참조.
/// 앵커 현재 상태를 읽고(<see cref="Reload"/>), 길이/상태 편집 시 <see cref="IInstructor.SetAnchor"/>로 즉시 반영한다.
/// </summary>
public sealed partial class AnchorViewModel : ObservableObject
{
    private readonly IInstructor _instructor;
    private bool _loading;

    public AnchorViewModel(IInstructor instructor)
    {
        _instructor = instructor;
        Reload();
    }

    [ObservableProperty] private int _anchorCount;

    // PORT
    [ObservableProperty] private int _statusPort;          // m_wAnchStatus[PORT]
    [ObservableProperty] private double _lengthPort;       // m_AnchLength[PORT]
    [ObservableProperty] private double _totalLengthPort;  // m_AnchorTotalLength[PORT] (읽기 전용 표시)

    // STBD
    [ObservableProperty] private int _statusStbd;
    [ObservableProperty] private double _lengthStbd;
    [ObservableProperty] private double _totalLengthStbd;

    partial void OnStatusPortChanged(int value)
    {
        if (!_loading) _instructor.SetAnchor(new AnchorCommand(SimulationConstants.Port) { Status = (ushort)value });
    }

    partial void OnLengthPortChanged(double value)
    {
        if (!_loading) _instructor.SetAnchor(new AnchorCommand(SimulationConstants.Port) { Length = value });
    }

    partial void OnStatusStbdChanged(int value)
    {
        if (!_loading) _instructor.SetAnchor(new AnchorCommand(SimulationConstants.Stbd) { Status = (ushort)value });
    }

    partial void OnLengthStbdChanged(double value)
    {
        if (!_loading) _instructor.SetAnchor(new AnchorCommand(SimulationConstants.Stbd) { Length = value });
    }

    /// <summary>엔진에서 현재 앵커 상태를 읽어서 표시값을 갱신한다.</summary>
    public void Reload()
    {
        AnchorState s = _instructor.GetAnchorState();
        _loading = true;
        AnchorCount = s.Count;
        StatusPort = s.Status[SimulationConstants.Port];
        LengthPort = s.Length[SimulationConstants.Port];
        TotalLengthPort = s.TotalLength[SimulationConstants.Port];
        StatusStbd = s.Status[SimulationConstants.Stbd];
        LengthStbd = s.Length[SimulationConstants.Stbd];
        TotalLengthStbd = s.TotalLength[SimulationConstants.Stbd];
        _loading = false;
    }
}
