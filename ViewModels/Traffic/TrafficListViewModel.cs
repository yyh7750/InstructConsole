using System.Collections.Generic;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using InstructConsole.Models.Traffic;

namespace InstructConsole.ViewModels.Traffic;

/// <summary>
/// 교통선/예인선 리스트 ViewModel. 원본 <c>CControlDlg</c> 의 m_listTraffic / m_listTug 대응.
/// </summary>
/// <remarks>
/// <see cref="UpdateTrafficList"/> 는 UI 스레드에서 호출되어야 한다(ObservableCollection 갱신).
/// 현재 라이브 교통선 공급원은 미구현(Instructor 의 교통선 채움 + MotionSolver/Datum 매핑이 선행 필요)이라
/// 실행 중에는 비어 있으며, 매핑 로직은 <see cref="TrafficListMapper"/> 로 단위 검증한다.
/// </remarks>
public sealed class TrafficListViewModel : ObservableObject
{
    public ObservableCollection<TrafficRow> TrafficShips { get; } = new();
    public ObservableCollection<TugRow> Tugs { get; } = new();

    /// <summary>교통선 배열로 두 리스트를 갱신한다.</summary>
    /// <param name="ships">교통선 배열.</param>
    /// <param name="count">유효 개수(원본 m_wTrafficCount).</param>
    /// <param name="tugCount">예인선 개수(원본 Instructor::m_nTugCout).</param>
    public void UpdateTrafficList(IReadOnlyList<TrafficShip> ships, int count, int tugCount)
    {
        (List<TrafficRow> traffic, List<TugRow> tugs) = TrafficListMapper.Build(ships, count, tugCount);

        TrafficShips.Clear();
        foreach (TrafficRow row in traffic)
        {
            TrafficShips.Add(row);
        }

        Tugs.Clear();
        foreach (TugRow row in tugs)
        {
            Tugs.Add(row);
        }
    }
}
