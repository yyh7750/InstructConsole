using InstructConsole.Models.Engine;
using InstructConsole.Services.Core;

namespace InstructConsole.ViewModels.Engine;

/// <summary>
/// 자선 엔진 ViewModel. 원본 <c>CEngineDlg</c> 참조. PORT/STBD 양 측면 VM을 보유한다.
/// 엔진 현재 상태를 읽어(<see cref="Reload"/>) 표시값과 기능성(축/VSP/MHC/엔진종류)에 맞춘다.
/// </summary>
public sealed class EngineViewModel
{
    private readonly IInstructor _instructor;

    public EngineViewModel(IInstructor instructor)
    {
        _instructor = instructor;
        Port = new EngineSideViewModel(instructor, 0);
        Stbd = new EngineSideViewModel(instructor, 1);
        Reload();
    }

    public EngineSideViewModel Port { get; }
    public EngineSideViewModel Stbd { get; }

    /// <summary>엔진 현재 상태를 읽어서 양 측면에 분배한다.</summary>
    public void Reload()
    {
        EngineState s = _instructor.GetEngineState();
        bool isVsp = s.MDevType == EngineConstants.MdevVsp;
        bool isMhc = s.OwnshipType == EngineConstants.OwnshipMhc;
        bool hasDiesel = s.EngineType != EngineConstants.Turbine;    // DIESEL 또는 CODOG
        bool hasTurbine = s.EngineType != EngineConstants.Diesel;    // TURBINE 또는 CODOG

        Port.Reload(s.Port, isActive: true, hasDiesel, hasTurbine, isVsp, isMhc);
        Stbd.Reload(s.Stbd, isActive: s.IsTwinEngine, hasDiesel, hasTurbine, isVsp, isMhc);
    }
}
