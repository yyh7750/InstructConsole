using CommunityToolkit.Mvvm.ComponentModel;

namespace InstructConsole.ViewModels.Tug;

/// <summary>
/// 예인선 리스트 한 행(읽기 전용 표시). 원본 <c>CTugDlg</c> 리스트 컬럼 대응.
/// </summary>
public sealed partial class TugItemViewModel : ObservableObject
{
    public TugItemViewModel(int index, string name)
    {
        Index = index;
        Name = name;
    }

    /// <summary>교통선 배열의 절대 인덱스(원본 리스트의 ID).</summary>
    public int Index { get; }

    public string Name { get; }

    [ObservableProperty] private string _state = string.Empty;
    [ObservableProperty] private string _positionText = string.Empty;
    [ObservableProperty] private double _thrust;
    [ObservableProperty] private double _direction;

    /// <summary>현재 상태 플래그(원본 m_wTugFlag).</summary>
    public ushort Flag { get; set; }
}
