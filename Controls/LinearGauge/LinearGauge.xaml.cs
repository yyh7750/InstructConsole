using System.Windows;
using System.Windows.Controls;

namespace InstructConsole.Controls.LinearGauge;

/// <summary>
/// 리니어(수평 바) 게이지. 원본 OLE <c>CLGauge</c> 의 WPF 대체.
/// <see cref="Value"/> 를 트랙 상의 포인터 위치로 표시한다(음수 범위 지원).
/// </summary>
public partial class LinearGauge : UserControl
{
    private const double TrackLeft = 10.0;
    private const double TrackWidth = 180.0;
    private const double PointerWidth = 4.0;

    public LinearGauge()
    {
        InitializeComponent();
        UpdatePointer();
    }

    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value), typeof(double), typeof(LinearGauge),
        new PropertyMetadata(0.0, OnVisualChanged));

    public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(
        nameof(Minimum), typeof(double), typeof(LinearGauge),
        new PropertyMetadata(0.0, OnVisualChanged));

    public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
        nameof(Maximum), typeof(double), typeof(LinearGauge),
        new PropertyMetadata(100.0, OnVisualChanged));

    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title), typeof(string), typeof(LinearGauge), new PropertyMetadata(string.Empty));

    public double Value { get => (double)GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    public double Minimum { get => (double)GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }
    public double Maximum { get => (double)GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
    public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }

    private static void OnVisualChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => ((LinearGauge)d).UpdatePointer();

    private void UpdatePointer()
    {
        double pointerCenter = TrackLeft + GaugeMath.Fraction(Value, Minimum, Maximum) * TrackWidth;
        Canvas.SetLeft(Pointer, pointerCenter - PointerWidth / 2.0);

        // 0(또는 범위 시작) 기준선 위치
        double zeroCenter = TrackLeft + GaugeMath.Fraction(0.0, Minimum, Maximum) * TrackWidth;
        Canvas.SetLeft(CenterMark, zeroCenter);
    }
}
