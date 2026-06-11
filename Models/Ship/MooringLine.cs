using System.Runtime.InteropServices;
using InstructConsole.Models.Common;

namespace InstructConsole.Models.Ship;

/// <summary>
/// 계류삭(Mooring Line) 정보. (원본 C++ <c>MLine</c> 대응)
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 8, CharSet = CharSet.Ansi)]
public struct MooringLine
{
    [MarshalAs(UnmanagedType.Bool)] public bool IsDisplay;   // BOOL m_bDisplay
    public byte TargetType;                                  // BYTE m_byTargetType
    public ushort ChockId;                                   // WORD m_wChockId
    public ushort TargetId;                                  // WORD m_wTargetId
    public ushort BollardId;                                 // WORD m_wBollardId
    public ushort Command;                                   // WORD m_wCommand
    public double Tension;                                   // double m_Tension  [N]
    public Position3D BollardPos;                            // Pos3D m_BollardPos  [m]
}
