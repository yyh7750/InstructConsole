using InstructConsole.Models.Common;
using InstructConsole.Models.Engine;

namespace InstructConsole.Services.Core;

partial class Instructor
{
    public void SetEngine(EngineCommand command)
    {
        lock (_gate)
        {
            int i = command.Index;
            if (command.ClutchDieselConnect is { } cdc && _instData.IsClutchDiesel is { } cd && (uint)i < cd.Length)
                cd[i] = !cdc;
            if (command.ClutchTurbineConnect is { } ctc && _instData.IsClutchTurbine is { } ct && (uint)i < ct.Length)
                ct[i] = !ctc;
            if (command.EngineSel is { } es && _instData.EngineSel is { } sel && (uint)i < sel.Length)
                sel[i] = es;
            if (command.StartDiesel is { } sd && _instData.IsDieselStart is { } dst && (uint)i < dst.Length)
                dst[i] = sd;
            if (command.StartTurbine is { } st && _instData.IsTurbineStart is { } tst && (uint)i < tst.Length)
                tst[i] = st;
            if (command.SemiMode is { } sm && _instData.IsSemiMode is { } smm && (uint)i < smm.Length)
                smm[i] = sm;
            if (command.ManeuverMode is { } mm && _instData.ManeuverMode is { } mmm && (uint)i < mmm.Length)
                mmm[i] = mm;
            if (command.SemiDieselRPM is { } sr && _instData.SemiDieselRPM is { } sra && (uint)i < sra.Length)
                sra[i] = sr;
            if (command.SemiLongPitch is { } slp && _instData.SemiLongPitch is { } slpa && (uint)i < slpa.Length)
                slpa[i] = slp;
            if (command.SemiTranPitch is { } stp && _instData.SemiTranPitch is { } stpa && (uint)i < stpa.Length)
                stpa[i] = stp;
            if (command.VSPEngSpeed is { } vss && _instData.VSPEngSpeed is { } vssa && (uint)i < vssa.Length)
                vssa[i] = vss;
            if (command.DieselCommand is { } dcmd && _instData.DieselCmd is { } dca && (uint)i < dca.Length)
                dca[i] = dcmd;
            if (command.TurbineCommand is { } tcmd && _instData.TurbineCmd is { } tca && (uint)i < tca.Length)
                tca[i] = tcmd;
        }
    }

    public EngineState GetEngineState()
    {
        lock (_gate)
        {
            return new EngineState(
                _instData.IsTwinEngine,
                _instData.EngineType,
                _instData.MDevType,
                _instData.OwnshipType,
                ReadEngineSide(SimulationConstants.Port),
                ReadEngineSide(SimulationConstants.Stbd));
        }
    }

    private EngineSideState ReadEngineSide(int i) => new(
        ClutchDieselConnected:  !BAt(_instData.IsClutchDiesel,    i),
        ClutchTurbineConnected: !BAt(_instData.IsClutchTurbine,   i),
        ConnectedDiesel:        !BAt(_instData.IsClutchDieselAck,  i),
        ConnectedTurbine:       !BAt(_instData.IsClutchTurbineAck, i),
        StartDiesel:             BAt(_instData.IsDieselStart,  i),
        StartTurbine:            BAt(_instData.IsTurbineStart, i),
        RunDiesel:               BAt(_instData.IsDieselRun,    i),
        RunTurbine:              BAt(_instData.IsTurbineRun,   i),
        SemiMode:                BAt(_instData.IsSemiMode,     i),
        ManeuverMode:            IAt(_instData.ManeuverMode,   i),
        SemiDieselRPM:           YAt(_instData.SemiDieselRPM,  i),
        SemiLongPitch:           YAt(_instData.SemiLongPitch,  i),
        SemiTranPitch:           YAt(_instData.SemiTranPitch,  i),
        VSPEngSpeed:             YAt(_instData.VSPEngSpeed,    i),
        DieselShaft:             DAt(_instData.DieselShaft,    i),
        TurbineShaft:            DAt(_instData.TurbineShaft,   i),
        DieselRPM:               DAt(_instData.DieselRPM,      i),
        TurbineRPM:              DAt(_instData.TurbineRPM,     i),
        DieselCommand:           DAt(_instData.DieselCmd,      i),
        TurbineCommand:          DAt(_instData.TurbineCmd,     i));
}
