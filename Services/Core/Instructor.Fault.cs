using InstructConsole.Models.Alarm;
using InstructConsole.Models.Common;

namespace InstructConsole.Services.Core;

partial class Instructor
{
    public void SetFaults(FaultState f)
    {
        lock (_gate)
        {
            if (_instData.IsAlarm is { Length: >= 6 } alarm)
            {
                alarm[0] = f.Alarm0; alarm[1] = f.Alarm1; alarm[2] = f.Alarm2;
                alarm[3] = f.Alarm3; alarm[4] = f.Alarm4; alarm[5] = f.Alarm5;
            }

            if (_instData.IsFailEngine is { } eng)
            {
                eng[SimulationConstants.Port] = f.FailDieselPort;
                eng[SimulationConstants.Stbd] = f.FailDieselStbd;
            }
            if (_instData.IsFailTurbine is { } tur)
            {
                tur[SimulationConstants.Port] = f.FailTurbinePort;
                tur[SimulationConstants.Stbd] = f.FailTurbineStbd;
            }
            if (_instData.IsFailPitch is { } pit)
            {
                pit[SimulationConstants.Port] = f.FailCPPPort;
                pit[SimulationConstants.Stbd] = f.FailCPPStbd;
            }

            _instData.IsFailSteerPumpMain = f.FailMainPump;
            _instData.IsFailSteerPumpSub = f.FailSubPump;
            _instData.IsFailSteeringWheel = f.FailWheel;
            _instData.IsFailGyroFail = f.FailGyro;
            _instData.IsFailGyroAbnormal = f.FailGyroAbnormal;
            _instData.IsFailRadar = f.FailRadar;
            _instData.IsFailGPS = f.FailGPS;
            _instData.IsFailLOG = f.FailLOG;
            _instData.IsFailECHO = f.FailEcho;
        }
    }

    public FaultState GetFaults()
    {
        lock (_gate)
        {
            bool[]? alarm = _instData.IsAlarm;
            bool[]? eng = _instData.IsFailEngine;
            bool[]? tur = _instData.IsFailTurbine;
            bool[]? pit = _instData.IsFailPitch;

            return new FaultState
            {
                Alarm0 = alarm is { Length: > 0 } && alarm[0],
                Alarm1 = alarm is { Length: > 1 } && alarm[1],
                Alarm2 = alarm is { Length: > 2 } && alarm[2],
                Alarm3 = alarm is { Length: > 3 } && alarm[3],
                Alarm4 = alarm is { Length: > 4 } && alarm[4],
                Alarm5 = alarm is { Length: > 5 } && alarm[5],
                FailDieselPort = eng is { } && eng[SimulationConstants.Port],
                FailDieselStbd = eng is { } && eng[SimulationConstants.Stbd],
                FailTurbinePort = tur is { } && tur[SimulationConstants.Port],
                FailTurbineStbd = tur is { } && tur[SimulationConstants.Stbd],
                FailCPPPort = pit is { } && pit[SimulationConstants.Port],
                FailCPPStbd = pit is { } && pit[SimulationConstants.Stbd],
                FailMainPump = _instData.IsFailSteerPumpMain,
                FailSubPump = _instData.IsFailSteerPumpSub,
                FailWheel = _instData.IsFailSteeringWheel,
                FailGyro = _instData.IsFailGyroFail,
                FailGyroAbnormal = _instData.IsFailGyroAbnormal,
                FailRadar = _instData.IsFailRadar,
                FailGPS = _instData.IsFailGPS,
                FailLOG = _instData.IsFailLOG,
                FailEcho = _instData.IsFailECHO,
            };
        }
    }
}
