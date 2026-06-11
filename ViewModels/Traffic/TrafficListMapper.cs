using System.Collections.Generic;
using InstructConsole.Models.Common;
using InstructConsole.Models.Traffic;
using InstructConsole.Models.Tug;

namespace InstructConsole.ViewModels.Traffic;

/// <summary>
/// 교통선 배열을 교통선/예인선 리스트 행으로 분류·변환한다.
/// 원본 <c>CControlDlg::UpdateTrafficList</c>(+<c>TugCommand</c>) 의 이식(순수 함수).
/// </summary>
public static class TrafficListMapper
{
    /// <summary>
    /// 분류 규칙(원본 그대로):
    /// <list type="bullet">
    ///   <item><paramref name="tugCount"/> &gt; 0 이면 뒤쪽 <paramref name="tugCount"/>개가 예인선(인덱스 분할).</item>
    ///   <item>아니면 <see cref="TrafficShip.ShipType"/> == <see cref="TrafficShipType.Tug"/> 인 항목이 예인선.</item>
    /// </list>
    /// </summary>
    /// <param name="ships">교통선 배열.</param>
    /// <param name="count">유효 개수(원본 m_wTrafficCount).</param>
    /// <param name="tugCount">예인선 개수(원본 Instructor::m_nTugCout).</param>
    public static (List<TrafficRow> Traffic, List<TugRow> Tugs) Build(
        IReadOnlyList<TrafficShip> ships, int count, int tugCount)
    {
        var traffic = new List<TrafficRow>();
        var tugs = new List<TugRow>();

        int n = System.Math.Min(count, ships.Count);
        for (int i = 0; i < n; i++)
        {
            TrafficShip s = ships[i];

            bool isTug = tugCount > 0
                ? i >= count - tugCount
                : s.ShipType == (ushort)TrafficShipType.Tug;

            string id = i.ToString("D3");

            if (!isTug)
            {
                traffic.Add(new TrafficRow(
                    id,
                    s.ShipName,
                    s.ShipTypeName,
                    s.TShipLatLon.Latitude,
                    s.TShipLatLon.Longitude,
                    NormalizeHeading(s.TrafficHeading),
                    ToKnots(s.LongVel)));
            }
            else
            {
                tugs.Add(new TugRow(
                    id,
                    s.ShipName,
                    s.ShipTypeName,
                    s.TShipLatLon.Latitude,
                    s.TShipLatLon.Longitude,
                    s.MaxTugForce / 1000.0,
                    TugCommandText(s.TugCommand)));
            }
        }

        return (traffic, tugs);
    }

    /// <summary>선수방위 0~360 정규화. (원본 UpdateTrafficList 의 정규화 로직, 정수 나눗셈 그대로)</summary>
    private static double NormalizeHeading(double heading)
    {
        double d = heading;
        if (d < 0)
        {
            int n1 = (int)(d / -360.0);
            d += (n1 + 1) * 360.0;
        }
        else if (d > 0)
        {
            int n1 = (int)(d / 360.0);
            d -= n1 * 360.0;
        }
        return d;
    }

    /// <summary>예인선 명령 텍스트. (원본 <c>CControlDlg::TugCommand</c>)</summary>
    private static string TugCommandText(ushort command) => (TugCommandCode)command switch
    {
        TugCommandCode.Start => "Start Tug",
        TugCommandCode.Quit => "Quit Tug",
        TugCommandCode.MoveOnTL => "Moving on T.L.",
        TugCommandCode.Alongside => "Tow Position",
        TugCommandCode.MoveToTL => "Move to T.L.",
        TugCommandCode.Connect => "Connect",
        TugCommandCode.Disconnect => "Disconnect",
        TugCommandCode.Push => "Push",
        TugCommandCode.Pull => "Pull",
        _ => string.Empty,
    };

    private static double ToKnots(double metersPerSec) => metersPerSec * 3600.0 / SimulationConstants.NMile;
}
