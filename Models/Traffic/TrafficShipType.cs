namespace InstructConsole.Models.Traffic;

/// <summary>
/// 교통선 종류. (원본 C++ <c>commonstruct.hpp</c> 의 <c>TSTYPE_*</c> enum 대응, 값 순서 동일)
/// <see cref="TrafficShip.ShipType"/> 값.
/// </summary>
public enum TrafficShipType
{
    Ship = 0,    // TSTYPE_SHIP
    Buoy,        // TSTYPE_BUOY (부표)
    Fish,        // TSTYPE_FISH (어망)
    Human,       // TSTYPE_HUMAN (익수자)
    Air,         // TSTYPE_AIR (항공기)
    Sub,         // TSTYPE_SUB (잠수체)
    Tug,         // TSTYPE_TUG (예인선)
    Ownship,     // TSTYPE_OWNSHIP (다른 시뮬레이터 자선)
}
