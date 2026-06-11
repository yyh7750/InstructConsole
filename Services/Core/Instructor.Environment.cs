using InstructConsole.Models.Environment;

namespace InstructConsole.Services.Core;

partial class Instructor
{
    public void SetEnvironment(EnvironmentCommand command)
    {
        lock (_gate)
        {
            if (command.WaveHeight is { } waveH) _instData.CmdWaveHeight = waveH;
            if (command.WaveDir is { } waveD) _instData.CmdWaveDir = waveD;
            if (command.InstructWave is { } instWave) _instData.IsInstructWave = instWave;

            if (command.WindSpeed is { } windS) _instData.CmdWindSpeed = windS;
            if (command.WindDir is { } windD) _instData.CmdWindDir = windD;
            if (command.InstructWind is { } instWind) _instData.IsInstructWind = instWind;
            if (command.WindNoise is { } noise) _instData.IsWindNoise = noise;

            if (command.CurrentSpeed is { } curS) _instData.CmdCurrentSpeed = curS;
            if (command.CurrentDir is { } curD) _instData.CmdCurrentDir = curD;
            if (command.CurrentHeight is { } curH) _instData.CmdCurrentHeight = curH;
            if (command.InstructCurrent is { } instCur) _instData.IsInstructCurrent = instCur;

            if (command.WaterDepth is { } depth) _instData.CmdWaterDepth = depth;
            if (command.InstructDepth is { } instDepth) _instData.IsInstructDepth = instDepth;
        }
    }
}
