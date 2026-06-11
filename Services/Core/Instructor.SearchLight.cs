using InstructConsole.Models.SearchLight;

namespace InstructConsole.Services.Core;

partial class Instructor
{
    public void SetSearchLight(SearchLightCommand command)
    {
        lock (_gate)
        {
            int i = command.Index;
            if (_instData.IsSpotLight is { } power   && (uint)i < power.Length   && command.Power     is { } p) power[i]   = p;
            if (_instData.SpotBearing is { } bearing && (uint)i < bearing.Length && command.Bearing   is { } b) bearing[i] = b;
            if (_instData.SpotElevation is { } elev  && (uint)i < elev.Length    && command.Elevation is { } e) elev[i]    = e;
            if (_instData.SpotWidth is { } width     && (uint)i < width.Length   && command.Width     is { } w) width[i]   = w;
        }
    }

    public SearchLightState GetSearchLightState()
    {
        lock (_gate)
        {
            int count = _instData.IsSpotLight?.Length ?? 0;
            var lights = new SearchLightEntry[count];
            for (int i = 0; i < count; i++)
            {
                lights[i] = new SearchLightEntry(
                    Power:     BAt(_instData.IsSpotLight,   i),
                    Bearing:   DAt(_instData.SpotBearing,   i),
                    Elevation: DAt(_instData.SpotElevation, i),
                    Width:     DAt(_instData.SpotWidth,     i));
            }
            return new SearchLightState(lights);
        }
    }
}
