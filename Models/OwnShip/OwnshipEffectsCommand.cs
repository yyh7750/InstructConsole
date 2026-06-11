namespace InstructConsole.Models.OwnShip;

/// <summary>
/// 자선 특수효과(3D 모델) 지령. 지정된 항목만 라이브 <c>InstData</c> 에 반영한다(null은 무시).
/// 원본 <c>CEtcDlg</c>(자선) 가 InstData 효과 플래그에 직접 기록하던 것을 대신한다.
/// </summary>
public readonly record struct OwnshipEffectsCommand
{
    public bool? Shot { get; init; }        // bShot (피격)
    public bool? Sink { get; init; }        // bSink (침몰)
    public bool? LifeTube { get; init; }    // bLifeTube (구명대)
    public bool? LifeBoat { get; init; }    // bLifeBoat (구명보트)
    public bool? LifeFlare { get; init; }   // bLifeFlare
    public bool? BoatFlare { get; init; }   // bBoatFlare
    public bool? Sonobuoy { get; init; }    // bSonobuoy
}
