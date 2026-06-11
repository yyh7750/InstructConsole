using CommunityToolkit.Mvvm.ComponentModel;
using InstructConsole.Models.OwnShip;
using InstructConsole.Services.Core;

namespace InstructConsole.ViewModels.Effects;

/// <summary>
/// 자선 특수효과(3D 모델) ViewModel. 원본 <c>CEtcDlg</c>(자선) 참조.
/// 값 변경 시 <see cref="IInstructor.SetOwnshipEffects"/>로 즉시 반영한다(양방향 UI↔엔진).
/// </summary>
public sealed partial class OwnshipEffectsViewModel : ObservableObject
{
    private readonly IInstructor _instructor;

    public OwnshipEffectsViewModel(IInstructor instructor)
    {
        _instructor = instructor;
    }

    [ObservableProperty] private bool _shot;        // bShot
    [ObservableProperty] private bool _sink;        // bSink
    [ObservableProperty] private bool _lifeTube;    // bLifeTube
    [ObservableProperty] private bool _lifeBoat;    // bLifeBoat
    [ObservableProperty] private bool _lifeFlare;   // bLifeFlare
    [ObservableProperty] private bool _boatFlare;   // bBoatFlare
    [ObservableProperty] private bool _sonobuoy;    // bSonobuoy

    partial void OnShotChanged(bool value) =>
        _instructor.SetOwnshipEffects(new OwnshipEffectsCommand { Shot = value });

    partial void OnSinkChanged(bool value) =>
        _instructor.SetOwnshipEffects(new OwnshipEffectsCommand { Sink = value });

    partial void OnLifeTubeChanged(bool value) =>
        _instructor.SetOwnshipEffects(new OwnshipEffectsCommand { LifeTube = value });

    partial void OnLifeBoatChanged(bool value) =>
        _instructor.SetOwnshipEffects(new OwnshipEffectsCommand { LifeBoat = value });

    partial void OnLifeFlareChanged(bool value) =>
        _instructor.SetOwnshipEffects(new OwnshipEffectsCommand { LifeFlare = value });

    partial void OnBoatFlareChanged(bool value) =>
        _instructor.SetOwnshipEffects(new OwnshipEffectsCommand { BoatFlare = value });

    partial void OnSonobuoyChanged(bool value) =>
        _instructor.SetOwnshipEffects(new OwnshipEffectsCommand { Sonobuoy = value });
}
