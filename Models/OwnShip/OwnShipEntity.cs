namespace InstructConsole.Models.OwnShip;

/// <summary>
/// 자선 DB 레코드. 원본 <c>COwnShipSet</c>([OwnShip] 테이블, RFX 컬럼) 대응.
/// </summary>
/// <param name="ShipName">선박명([ShipName], 조회 키).</param>
/// <param name="ShipID">선박 ID([ShipID]).</param>
/// <param name="Bow3D">선수 3D 모델명([Bow3D]).</param>
/// <param name="ShipType">선종([ShipType]).</param>
/// <param name="EngineType">엔진 종류([EngineType]).</param>
/// <param name="HullType">선체 종류([HullType]).</param>
/// <param name="ManeuverDevType">조종장치 종류([ManeuverDevType]).</param>
/// <param name="MaxSpeed">최대 속력([MaxSpeed]).</param>
/// <param name="NoAnchor">앵커 수([NoAnchor]).</param>
/// <param name="NoWinch">윈치 수([NoWinch]).</param>
/// <param name="BowThruster">선수 스러스터 유무([BowThruster]).</param>
/// <param name="SternThruster">선미 스러스터 유무([SternThruster]).</param>
public sealed record OwnShipEntity(
    string ShipName,
    string ShipID,
    string Bow3D,
    int ShipType,
    int EngineType,
    int HullType,
    int ManeuverDevType,
    double MaxSpeed,
    int NoAnchor,
    int NoWinch,
    bool BowThruster,
    bool SternThruster);
