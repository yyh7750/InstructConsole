using InstructConsole.Models.Anchor;

namespace InstructConsole.Services.Core;

partial class Instructor
{
    public void SetAnchor(AnchorCommand command)
    {
        lock (_gate)
        {
            if (command.Status is { } status && _instData.AnchStatus is { } st && command.Index < st.Length)
                st[command.Index] = status;

            if (command.Length is { } length && _instData.AnchLength is { } len && command.Index < len.Length)
                len[command.Index] = length;
        }
    }

    public AnchorState GetAnchorState()
    {
        lock (_gate)
        {
            ushort[] status = _instData.AnchStatus is { } st ? (ushort[])st.Clone() : new ushort[2];
            double[] length = _instData.AnchLength is { } len ? (double[])len.Clone() : new double[2];
            double[] total = _instData.AnchorTotalLength is { } tot ? (double[])tot.Clone() : new double[2];
            return new AnchorState(_instData.AnchorCount, status, length, total);
        }
    }
}
