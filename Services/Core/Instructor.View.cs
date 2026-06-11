using InstructConsole.Models.Viewpoint;

namespace InstructConsole.Services.Core;

partial class Instructor
{
    public void SetView(ViewCommand command)
    {
        lock (_gate)
        {
            if (command.ZoomInOut is { } zoom) _instData.ZoomInOut = zoom;
            if (command.ViewPoint is { } vp) _instData.ViewPoint = vp;
            if (command.ViewShipNum is { } vs) _instData.ViewShipNum = vs;
        }
    }
}
