using System;
using InstructConsole.Models.Simulation;

namespace InstructConsole.Services.Core;

/// <summary>
/// 운동 계산기 추상화. 원본 <c>MotionSolver</c> 역할로 외부 물리 계산기(Math 서버)를 교체 가능하게 하는 브리지.
/// 입력(<c>Inst2MathData</c>) 직렬화, 운동 결과(<c>Math2InstData</c>) 역직렬화 후 InstData에 반영한다.
/// (물리 처리기를 독립적으로 교체할 수 있으므로 테스트도 분리 가능)
/// </summary>
public interface IMotionSolver : IDisposable
{
    /// <summary>매 시뮬레이션 틱 초기화: 자선/추진/환경 운동데이터. (원본 <c>Initialize</c>)</summary>
    void Initialize(ref InstData data);

    /// <summary>
    /// 한 틱 단계: 현재 InstData로 입력 직렬화 + 원격 운동 결과 역직렬화 + InstData에 반영.
    /// (원본 <c>SendData</c> + <c>ReceiveData</c> + <c>UpdateMotionData</c>)
    /// </summary>
    /// <returns>이번 운동 결과를 반영했으면 true.</returns>
    bool Step(ref InstData data);
}
