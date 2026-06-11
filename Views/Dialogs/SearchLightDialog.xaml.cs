using System.Windows;

namespace InstructConsole.Views.Dialogs;

public partial class SearchLightDialog : Window
{
    public SearchLightDialog()
    {
        InitializeComponent();
    }

    private void OnClose(object sender, RoutedEventArgs e) => Close();
}
