using InstructConsole.Models.SignalFlag;

namespace InstructConsole.Services.Core;

partial class Instructor
{
    // [마스트 위치 0-3][슬롯 0-3]
    private readonly FlagType[,] _signalFlags = CreateSignalFlagData();

    private static FlagType[,] CreateSignalFlagData()
    {
        var arr = new FlagType[4, 4];
        for (int p = 0; p < 4; p++)
            for (int s = 0; s < 4; s++)
                arr[p, s] = FlagType.None;
        return arr;
    }

    public void SetSignalFlag(SignalFlagCommand command)
    {
        lock (_gate)
        {
            int p = (int)command.Position;
            _signalFlags[p, 0] = command.Flag1;
            _signalFlags[p, 1] = command.Flag2;
            _signalFlags[p, 2] = command.Flag3;
            _signalFlags[p, 3] = command.Flag4;

            _instData.ShipFlag.Mast  = (short)p;
            _instData.ShipFlag.One   = (short)command.Flag1;
            _instData.ShipFlag.Two   = (short)command.Flag2;
            _instData.ShipFlag.Three = (short)command.Flag3;
            _instData.ShipFlag.Four  = (short)command.Flag4;
        }
    }

    public SignalFlagState GetSignalFlagState()
    {
        lock (_gate)
        {
            var copy = new FlagType[4, 4];
            for (int p = 0; p < 4; p++)
                for (int s = 0; s < 4; s++)
                    copy[p, s] = _signalFlags[p, s];
            return new SignalFlagState(copy);
        }
    }
}
