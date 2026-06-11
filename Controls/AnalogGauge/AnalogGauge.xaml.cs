using System.Windows;
using System.Windows.Controls;

namespace InstructConsole.Controls.AnalogGauge;

/// <summary>
/// 아날로그(원형) 게이지. 원본 OLE <c>CAGauge</c> 의 WPF 대체.
/// <see cref="Value"/> 를 <see cref="StartAngle"/>~(StartAngle+<see cref="SweepAngle"/>) 범위의 바늘 각도로 표시한다.
/// </summary>
public partial class AnalogGauge : UserControl
{
    public AnalogGauge()
    {
        InitializeComponent();
        UpdateNeedle();
    }

    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value), typeof(double), typeof(AnalogGauge),
        new PropertyMetadata(0.0, OnVisualChanged));

    public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(
        nameof(Minimum), typeof(double), typeof(AnalogGauge),
        new PropertyMetadata(0.0, OnVisualChanged));

    public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
        nameof(Maximum), typeof(double), typeof(AnalogGauge),
        new PropertyMetadata(100.0, OnVisualChanged));

    public static readonly DependencyProperty StartAngleProperty = DependencyProperty.Register(
        nameof(StartAngle), typeof(double), typeof(AnalogGauge),
        new PropertyMetadata(-120.0, OnVisualChanged));

    public static readonly DependencyProperty SweepAngleProperty = DependencyProperty.Register(
        nameof(SweepAngle), typeof(double), typeof(AnalogGauge),
        new PropertyMetadata(240.0, OnVisualChanged));

    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title), typeof(string), typeof(AnalogGauge), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty UnitProperty = DependencyProperty.Register(
        nameof(Unit), typeof(string), typeof(AnalogGauge), new PropertyMetadata(string.Empty));

    public double Value { get => (double)GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    public double Minimum { get => (double)GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }
    public double Maximum { get => (double)GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
    public double StartAngle { get => (double)GetValue(StartAngleProperty); set => SetValue(StartAngleProperty, value); }
    public double SweepAngle { get => (double)GetValue(SweepAngleProperty); set => SetValue(SweepAngleProperty, value); }
    public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string Unit { get => (string)GetValue(UnitProperty); set => SetValue(UnitProperty, value); }

    private static void OnVisualChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => ((AnalogGauge)d).UpdateNeedle();

    private void UpdateNeedle()
        => NeedleRotation.Angle = GaugeMath.NeedleAngle(Value, Minimum, Maximum, StartAngle, SweepAngle);
}
