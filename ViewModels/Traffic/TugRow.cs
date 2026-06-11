namespace InstructConsole.ViewModels.Traffic;

/// <summary>
/// 예인선 리스트 한 행. 원본 <c>CControlDlg</c> 의 m_listTug 컬럼
/// (ID / Name / Type / Lat / Long / Max.Force / Command) 대응.
/// </summary>
public sealed record TugRow(
    string Id,
    string Name,
    string Type,
    double Latitude,
    double Longitude,
    double MaxForce,    // [tonf] = m_MaxTugForce / 1000
    string Command);
