using System;

namespace InstructConsole.Controls;

/// <summary>
/// 게이지 표시 계산(순수 함수). 바늘 각도/리니어 위치 변환.
/// </summary>
public static class GaugeMath
{
    /// <summary>값을 바늘 각도[deg]로 변환. 범위를 벗어나면 끝각으로 클램프.</summary>
    /// <param name="value">현재 값.</param>
    /// <param name="min">최소값(= startAngle 위치).</param>
    /// <param name="max">최대값(= startAngle + sweepAngle 위치).</param>
    /// <param name="startAngle">최소값에 대응하는 각도[deg].</param>
    /// <param name="sweepAngle">전체 스윕 각도[deg].</param>
    public static double NeedleAngle(double value, double min, double max, double startAngle, double sweepAngle)
        => startAngle + Fraction(value, min, max) * sweepAngle;

    /// <summary>값의 정규화 위치 [0..1]. 범위를 벗어나면 클램프.</summary>
    public static double Fraction(double value, double min, double max)
    {
        if (max <= min)
        {
            return 0.0;
        }
        return Math.Clamp((value - min) / (max - min), 0.0, 1.0);
    }
}
