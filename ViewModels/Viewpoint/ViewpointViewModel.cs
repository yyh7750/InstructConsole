using CommunityToolkit.Mvvm.ComponentModel;
using InstructConsole.Models.Viewpoint;
using InstructConsole.Services.Core;

namespace InstructConsole.ViewModels.Viewpoint;

/// <summary>
/// 뷰포인트/시점 설정 ViewModel. 원본 <c>CViewDlg</c> 참조.
/// 편집 시 <see cref="IInstructor.SetView"/>로 즉시 반영한다(양방향 UI↔엔진).
/// </summary>
public sealed partial class ViewpointViewModel : ObservableObject
{
    private readonly IInstructor _instructor;

    public ViewpointViewModel(IInstructor instructor)
    {
        _instructor = instructor;
    }

    [ObservableProperty] private int _viewPoint;     // lViewPoint
    [ObservableProperty] private int _viewShipNum;   // nViewShipNum
    [ObservableProperty] private int _zoomInOut;     // nZoomInOut

    partial void OnViewPointChanged(int value) =>
        _instructor.SetView(new ViewCommand { ViewPoint = value });

    partial void OnViewShipNumChanged(int value) =>
        _instructor.SetView(new ViewCommand { ViewShipNum = value });

    partial void OnZoomInOutChanged(int value) =>
        _instructor.SetView(new ViewCommand { ZoomInOut = value });
}
