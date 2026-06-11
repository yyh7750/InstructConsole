namespace InstructConsole.Models.Viewpoint;

/// <summary>
/// 뷰포인트/줌 설정 지령. 지정된 항목만 라이브 <c>InstData</c> 에 반영한다(null은 무시).
/// 원본 <c>CViewDlg</c> 가 InstData 뷰 필드에 직접 기록하던 것을 대신한다.
/// </summary>
public readonly record struct ViewCommand
{
    public int? ZoomInOut { get; init; }      // nZoomInOut
    public int? ViewPoint { get; init; }      // lViewPoint
    public int? ViewShipNum { get; init; }    // nViewShipNum
}
