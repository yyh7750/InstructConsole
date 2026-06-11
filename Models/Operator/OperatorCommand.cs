namespace InstructConsole.Models.Operator;

/// <summary>
/// 운전자(IOS) 조작 지령. 지정된 항목만 라이브 <c>InstData</c> 에 반영한다(null은 무시).
/// 원본 <c>CControlDlg</c> 의 러더/엔진/스러스터 핸들러가 InstData 명령 필드에 직접 기록하던 것을 대신한다.
/// </summary>
public readonly record struct OperatorCommand
{
    /// <summary>러더 지령 [deg]. ±<see cref="RudderMaxDeg"/> 로 클램프. (원본 m_RudderCommand[0]/[1])</summary>
    public double? RudderCommand { get; init; }

    /// <summary>엔진 지령 [-1..1]. (원본 m_EngineCommand[0]/[1])</summary>
    public double? EngineCommand { get; init; }

    /// <summary>선수 스러스터 지령 [-1..1]. (원본 m_ThrustCmd[BOW])</summary>
    public double? BowThrusterCommand { get; init; }

    /// <summary>선미 스러스터 지령 [-1..1]. (원본 m_ThrustCmd[STERN])</summary>
    public double? SternThrusterCommand { get; init; }

    /// <summary>러더 지령 한계 [deg]. (원본 OnPORTRudderValue/OnSTBDRudderValue 의 45도 클램프)</summary>
    public const double RudderMaxDeg = 45.0;
}
