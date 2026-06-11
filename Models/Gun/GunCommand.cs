namespace InstructConsole.Models.Gun;

/// <summary>
/// 자선 포(Gun) 지령(4문 중 1문). 지정된 항목만 라이브 <c>InstData</c> 에 반영한다(null은 무시).
/// 원본 <c>CGunDlg</c>(자선) 가 InstData <c>stOwnShipGun[Index]</c> 에 직접 기록하던 것을 대신한다.
/// </summary>
/// <param name="Index">포 인덱스(0~3).</param>
public readonly record struct GunCommand(int Index)
{
    public double? Direction { get; init; }   // stOwnShipGun[Index].dGunDeg
    public bool? Fire { get; init; }           // stOwnShipGun[Index].bGunShot
}
