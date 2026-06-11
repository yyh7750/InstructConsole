using System.Runtime.InteropServices;

namespace InstructConsole.Models.Motion;

/// <summary>
/// IOS → Math(물리) 예인선 명령. (원본 C++ <c>Inst2MathTug</c> 대응)
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 8)]
public struct Inst2MathTug
{
    public int Command;                                    // m_iCommand
    public int Position;                                   // m_iPosition
    [MarshalAs(UnmanagedType.Bool)] public bool IsCWDir;   // BOOL m_bCWDir (TRUE=CW)
    public double ForceRatio;                              // m_ForceRatio
    public double ForceDir;                                // m_ForceDir
}
