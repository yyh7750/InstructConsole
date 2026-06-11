using System.Text;
using InstructConsole.Models.Winch;

namespace InstructConsole.Services.Core;

partial class Instructor
{
    private const byte WinchBollard = 0;   // WINCH_BOLLARD: 계류줄이 볼라드에 연결됨을 나타내는 TargetType 값
    public void SetWinch(WinchCommand command)
    {
        lock (_gate)
        {
            if (_instData.MooringLine is not { } lines || (uint)command.ChockIndex >= lines.Length) return;

            int i = command.ChockIndex;
            if (command.BollardId is { } bid)
            {
                lines[i].BollardId = (ushort)bid;
                if (_instData.BollardPos is { } bp && (uint)bid < bp.Length)
                    lines[i].BollardPos = bp[bid];
            }
            if (command.Command is { } cmd)  lines[i].Command = (ushort)cmd;
            if (command.Tension is { } t)    lines[i].Tension = t * 1000.0;
            if (command.Connected is { } con)
            {
                lines[i].IsDisplay = con;
                if (con) lines[i].TargetType = WinchBollard;
            }
        }
    }

    public WinchState GetWinchState()
    {
        lock (_gate)
        {
            int bollardCount = _instData.BollardCount;
            var names = new string[bollardCount];
            for (int j = 0; j < bollardCount; j++) names[j] = DecodeBollardName(j);

            int chocks = _instData.MooringLine?.Length ?? 0;
            var lineStates = new WinchLineState[chocks];
            for (int i = 0; i < chocks; i++)
            {
                var ml = _instData.MooringLine![i];
                lineStates[i] = new WinchLineState(
                    Connected:  ml.IsDisplay,
                    CanConnect: ml.TargetType == WinchBollard,
                    BollardId:  ml.BollardId,
                    Command:    ml.Command,
                    Tension:    ml.Tension / 1000.0);
            }
            return new WinchState(names, _brkLoad, _initBrkLoad, lineStates);
        }
    }

    public void SetBreakingLoad(double value)
    {
        lock (_gate) _brkLoad = value;
    }

    private string DecodeBollardName(int index)
    {
        if (_instData.BollardName is not { } buf) return string.Empty;
        int start = index * 50;
        if (start + 50 > buf.Length) return string.Empty;
        int len = 0;
        while (len < 50 && buf[start + len] != 0) len++;
        return Encoding.ASCII.GetString(buf, start, len);
    }
}
