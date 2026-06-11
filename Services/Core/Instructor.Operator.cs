using System;
using InstructConsole.Models.Common;
using InstructConsole.Models.Operator;

namespace InstructConsole.Services.Core;

partial class Instructor
{
    public void SetCommand(OperatorCommand command)
    {
        lock (_gate)
        {
            if (command.RudderCommand is { } rudder && _instData.RudderCommand is not null)
            {
                double v = Math.Clamp(rudder, -OperatorCommand.RudderMaxDeg, OperatorCommand.RudderMaxDeg);
                _instData.RudderCommand[0] = v;
                _instData.RudderCommand[1] = v;
            }

            if (command.EngineCommand is { } engine && _instData.EngineCommand is not null)
            {
                double v = Math.Clamp(engine, -1.0, 1.0);
                _instData.EngineCommand[0] = v;
                _instData.EngineCommand[1] = v;
            }

            if (command.BowThrusterCommand is { } bow && _instData.ThrustCmd is not null)
                _instData.ThrustCmd[SimulationConstants.Bow] = Math.Clamp(bow, -1.0, 1.0);

            if (command.SternThrusterCommand is { } stern && _instData.ThrustCmd is not null)
                _instData.ThrustCmd[SimulationConstants.Stern] = Math.Clamp(stern, -1.0, 1.0);
        }
    }
}
