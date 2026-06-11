using InstructConsole.Models.Light;

namespace InstructConsole.Services.Core;

partial class Instructor
{
    public void SetLight(LightCommand command)
    {
        lock (_gate)
        {
            switch (command.Group)
            {
                case LightGroup.Nav:
                    if (_instData.IsLightNav is { } nav && (uint)command.Index < nav.Length)
                        nav[command.Index] = command.On;
                    break;
                case LightGroup.Sig1:
                    if (_instData.IsLightSig1 is { } sig1 && (uint)command.Index < sig1.Length)
                        sig1[command.Index] = command.On;
                    break;
                case LightGroup.Sig2:
                    if (_instData.IsLightSig2 is { } sig2 && (uint)command.Index < sig2.Length)
                        sig2[command.Index] = command.On;
                    break;
                case LightGroup.Whistle:
                    _instData.IsOwnshipWhistle = command.On;
                    break;
            }
        }
    }

    public LightState GetLightState()
    {
        lock (_gate)
        {
            bool[] nav  = _instData.IsLightNav  is { } n  ? (bool[])n.Clone()  : new bool[7];
            bool[] sig1 = _instData.IsLightSig1 is { } s1 ? (bool[])s1.Clone() : new bool[7];
            bool[] sig2 = _instData.IsLightSig2 is { } s2 ? (bool[])s2.Clone() : new bool[8];
            return new LightState(nav, sig1, sig2, _instData.IsOwnshipWhistle);
        }
    }
}
