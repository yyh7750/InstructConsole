using System.Windows;
using System.Windows.Controls;
using InstructConsole.ViewModels.SignalFlag;

namespace InstructConsole.Views.Dialogs;

public partial class SignalFlagDialog : Window
{
    public SignalFlagDialog()
    {
        InitializeComponent();
    }

    // 탭 전환 시 피커 선택을 초기화한다 (원본: 탭 전환 시 Select 버튼 비활성화)
    private void OnTabSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (DataContext is SignalFlagViewModel vm)
            vm.PickerSelectedFlag = null;
    }

    private void OnClose(object sender, RoutedEventArgs e) => Close();
}
