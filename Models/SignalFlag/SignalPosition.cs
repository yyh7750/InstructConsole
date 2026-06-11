namespace InstructConsole.Models.SignalFlag;

/// <summary>신호기 마스트 위치. (원본 Radio Button 순서: PortOut=0 ~ StbdOut=3)</summary>
public enum SignalPosition : short
{
    PortOut = 0,
    PortIn  = 1,
    StbdIn  = 2,
    StbdOut = 3,
}
