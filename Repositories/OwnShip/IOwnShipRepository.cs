using System.Collections.Generic;
using InstructConsole.Models.OwnShip;

namespace InstructConsole.Repository.OwnShip;

/// <summary>
/// 자선 DB([OwnShip]) 조회. 원본 <c>COwnShipSet</c> 의 열거/필터 조회 대응.
/// </summary>
public interface IOwnShipRepository
{
    /// <summary>전체 자선명 목록(선택 콤보용). 원본 <c>ownShipSet.Open()</c> 순회.</summary>
    IReadOnlyList<string> GetAllShipNames();

    /// <summary>선박명으로 자선 1건 조회(없으면 null). 원본 <c>m_strFilter="ShipName=?"</c> + Requery.</summary>
    OwnShipEntity? GetByName(string shipName);
}
