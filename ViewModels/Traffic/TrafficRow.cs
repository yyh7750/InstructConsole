namespace InstructConsole.ViewModels.Traffic;

/// <summary>
/// 교통선 리스트 한 행. 원본 <c>CControlDlg</c> 의 m_listTraffic 컬럼
/// (ID / Name / Type / Lat / Long / Heading / Speed) 대응.
/// </summary>
public sealed record TrafficRow(
    string Id,
    string Name,
    string Type,
    double Latitude,
    double Longitude,
    double Heading,
    double Speed);   // [knots]
