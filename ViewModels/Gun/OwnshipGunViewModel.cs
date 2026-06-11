using CommunityToolkit.Mvvm.ComponentModel;
using InstructConsole.Models.Gun;
using InstructConsole.Services.Core;

namespace InstructConsole.ViewModels.Gun;

/// <summary>
/// 자선 포 4문 ViewModel. 원본 <c>CGunDlg</c>(자선) 참조.
/// 방향/발사 편집 시 <see cref="IInstructor.SetOwnshipGun"/>으로 즉시 반영한다(양방향 UI↔엔진).
/// </summary>
public sealed partial class OwnshipGunViewModel : ObservableObject
{
    private readonly IInstructor _instructor;

    public OwnshipGunViewModel(IInstructor instructor)
    {
        _instructor = instructor;
    }

    [ObservableProperty] private double _gun1Direction;
    [ObservableProperty] private bool _gun1Fire;
    [ObservableProperty] private double _gun2Direction;
    [ObservableProperty] private bool _gun2Fire;
    [ObservableProperty] private double _gun3Direction;
    [ObservableProperty] private bool _gun3Fire;
    [ObservableProperty] private double _gun4Direction;
    [ObservableProperty] private bool _gun4Fire;

    partial void OnGun1DirectionChanged(double value) => _instructor.SetOwnshipGun(new GunCommand(0) { Direction = value });
    partial void OnGun1FireChanged(bool value) => _instructor.SetOwnshipGun(new GunCommand(0) { Fire = value });
    partial void OnGun2DirectionChanged(double value) => _instructor.SetOwnshipGun(new GunCommand(1) { Direction = value });
    partial void OnGun2FireChanged(bool value) => _instructor.SetOwnshipGun(new GunCommand(1) { Fire = value });
    partial void OnGun3DirectionChanged(double value) => _instructor.SetOwnshipGun(new GunCommand(2) { Direction = value });
    partial void OnGun3FireChanged(bool value) => _instructor.SetOwnshipGun(new GunCommand(2) { Fire = value });
    partial void OnGun4DirectionChanged(double value) => _instructor.SetOwnshipGun(new GunCommand(3) { Direction = value });
    partial void OnGun4FireChanged(bool value) => _instructor.SetOwnshipGun(new GunCommand(3) { Fire = value });
}
