using System.Windows.Controls;

namespace InstructConsole.Views.Panels;

/// <summary>
/// 메인 컨트롤 패널 뷰. DataContext 로 <see cref="ViewModels.Control.ControlViewModel"/> 를 받는다.
/// </summary>
public partial class ControlPanel : UserControl
{
    public ControlPanel()
    {
        InitializeComponent();
    }
}
