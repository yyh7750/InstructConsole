using InstructConsole.Models.OwnShip;

namespace InstructConsole.Services.Core;

partial class Instructor
{
    public void SetOwnshipEffects(OwnshipEffectsCommand command)
    {
        lock (_gate)
        {
            if (command.Shot is { } shot) _instData.IsShot = shot;
            if (command.Sink is { } sink) _instData.IsSink = sink;
            if (command.LifeTube is { } tube) _instData.IsLifeTube = tube;
            if (command.LifeBoat is { } boat) _instData.IsLifeBoat = boat;
            if (command.LifeFlare is { } lflare) _instData.IsLifeFlare = lflare;
            if (command.BoatFlare is { } bflare) _instData.IsBoatFlare = bflare;
            if (command.Sonobuoy is { } sono) _instData.IsSonobuoy = sono;
        }
    }
}
