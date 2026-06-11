namespace InstructConsole.Models.Light;

/// <summary>자선 등화 그룹. 원본 <c>m_bLightNav</c>/<c>m_bLightSig1</c>/<c>m_bLightSig2</c> 및 기적에 대응.</summary>
public enum LightGroup
{
    /// <summary>항해등 (m_bLightNav[7]).</summary>
    Nav,
    /// <summary>신호등 1 (m_bLightSig1[7]).</summary>
    Sig1,
    /// <summary>신호등 2 (m_bLightSig2[8]).</summary>
    Sig2,
    /// <summary>기적 (m_bOwnshipWhistle, 단일 항목 → Index 무시).</summary>
    Whistle,
}

/// <summary>
/// 자선 등화 지령(한 항목). 지정된 항목만 라이브 <c>InstData</c> 에 반영한다.
/// 원본 <c>CLightDlg</c>(자선) 가 InstData 의 등화 배열에 직접 기록하던 것을 대신한다.
/// </summary>
/// <param name="Group">등화 그룹.</param>
/// <param name="Index">그룹 내 인덱스(<see cref="LightGroup.Whistle"/> 는 무시).</param>
public readonly record struct LightCommand(LightGroup Group, int Index)
{
    /// <summary>점등(true)/소등(false).</summary>
    public bool On { get; init; }
}
