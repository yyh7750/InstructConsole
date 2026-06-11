namespace InstructConsole.Models.SearchLight;

/// <summary>
/// 서치라이트(SpotLight) 단일 지령. 원본 <c>CSearchLightDlg</c> 조작값 대응.
/// null 필드는 변경 없음을 의미한다(부분 업데이트 패턴).
/// </summary>
public readonly record struct SearchLightCommand
{
    /// <summary>대상 서치라이트 인덱스 (0=Light1, 1=Light2).</summary>
    public int Index { get; init; }

    /// <summary>전원 On/Off. (원본 <c>m_pLightOn[i]</c>)</summary>
    public bool? Power { get; init; }

    /// <summary>수평(방위) 각도 [deg, 0-360]. (원본 <c>m_pLightHorz[i]</c> / <c>SpotBearing</c>)</summary>
    public double? Bearing { get; init; }

    /// <summary>수직(고각) 각도 [deg]. (원본 <c>m_pLightVert[i]</c> / <c>SpotElevation</c>)</summary>
    public double? Elevation { get; init; }

    /// <summary>빔 폭 각도 [deg]. (원본 <c>m_pLightWide[i]</c> / <c>SpotWidth</c>)</summary>
    public double? Width { get; init; }
}
