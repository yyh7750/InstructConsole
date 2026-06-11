using InstructConsole.Models.Gun;

namespace InstructConsole.Services.Core;

partial class Instructor
{
    public void SetOwnshipGun(GunCommand command)
    {
        lock (_gate)
        {
            if (_instData.OwnShipGun is not { } guns || command.Index < 0 || command.Index >= guns.Length)
                return;

            if (command.Direction is { } dir) guns[command.Index].GunDeg = dir;
            if (command.Fire is { } fire) guns[command.Index].IsGunShot = fire;
        }
    }
}
