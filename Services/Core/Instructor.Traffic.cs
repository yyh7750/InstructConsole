using System.Collections.Generic;
using System.Linq;
using InstructConsole.Models.Traffic;
using InstructConsole.Models.Tug;

namespace InstructConsole.Services.Core;

partial class Instructor
{
    public void SetTrafficShips(IReadOnlyList<TrafficShip> ships, int tugCount)
    {
        lock (_gate)
        {
            _trafficShips = ships.ToArray();
            _tugCount = tugCount;
        }
    }

    public TrafficSnapshot GetTrafficSnapshot()
    {
        lock (_gate)
        {
            return new TrafficSnapshot((TrafficShip[])_trafficShips.Clone(), _trafficShips.Length, _tugCount);
        }
    }

    public void SetTug(TugCommand command)
    {
        lock (_gate)
        {
            int i = command.Index;
            if ((uint)i >= _trafficShips.Length) return;
            if (command.Command is { } cmd) _trafficShips[i].TugCommand = (ushort)cmd;
            if (command.Position is { } pos) _trafficShips[i].TugPosition = (ushort)pos;
            if (command.CWDir is { } cw) _trafficShips[i].IsTugCWDir = cw;
            if (command.Thrust is { } th) _trafficShips[i].TugThrust = th;
            if (command.Direction is { } dir) _trafficShips[i].TugDirection = dir;
        }
    }
}
