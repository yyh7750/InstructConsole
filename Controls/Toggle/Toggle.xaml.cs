using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace InstructConsole.Controls.Toggle;

/// <summary>
/// 온/오프 토글 스위치. 원본 OLE <c>CToggle</c> 의 WPF 대체.
/// 클릭 시 <see cref="IsOn"/> 이 반전되며(양방향 바인딩), 상태에 따라 캡션/색이 바뀐다.
/// </summary>
public partial class Toggle : UserControl
{
    private static readonly Brush OnBrush = new SolidColorBrush(Color.FromRgb(0x2E, 0x7D, 0x32));   // 녹색
    private static readonly Brush OffBrush = new SolidColorBrush(Color.FromRgb(0x37, 0x42, 0x4F));  // 회색

    public Toggle()
    {
        InitializeComponent();
        MouseLeftButtonUp += OnClick;
        UpdateVisual();
    }

    public static readonly DependencyProperty IsOnProperty = DependencyProperty.Register(
        nameof(IsOn), typeof(bool), typeof(Toggle),
        new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnVisualChanged));

    public static readonly DependencyProperty OnCaptionProperty = DependencyProperty.Register(
        nameof(OnCaption), typeof(string), typeof(Toggle), new PropertyMetadata("ON", OnVisualChanged));

    public static readonly DependencyProperty OffCaptionProperty = DependencyProperty.Register(
        nameof(OffCaption), typeof(string), typeof(Toggle), new PropertyMetadata("OFF", OnVisualChanged));

    /// <summary>현재 상태(true=ON).</summary>
    public bool IsOn { get => (bool)GetValue(IsOnProperty); set => SetValue(IsOnProperty, value); }

    /// <summary>ON 일 때 캡션.</summary>
    public string OnCaption { get => (string)GetValue(OnCaptionProperty); set => SetValue(OnCaptionProperty, value); }

    /// <summary>OFF 일 때 캡션.</summary>
    public string OffCaption { get => (string)GetValue(OffCaptionProperty); set => SetValue(OffCaptionProperty, value); }

    private static void OnVisualChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => ((Toggle)d).UpdateVisual();

    private void OnClick(object sender, MouseButtonEventArgs e) => IsOn = !IsOn;

    private void UpdateVisual()
    {
        Body.Background = IsOn ? OnBrush : OffBrush;
        Caption.Text = IsOn ? OnCaption : OffCaption;
    }
}
