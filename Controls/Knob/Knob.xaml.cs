using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace InstructConsole.Controls.Knob;

/// <summary>
/// 회전 노브(값 입력). 원본 OLE <c>CKnob</c> 의 WPF 대체.
/// <see cref="Value"/> 를 지시선 각도로 표시하며, 마우스 휠로 <see cref="Step"/> 만큼 증감한다(양방향 바인딩).
/// </summary>
public partial class Knob : UserControl
{
    public Knob()
    {
        InitializeComponent();
        MouseWheel += OnMouseWheel;
        UpdateVisual();
    }

    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value), typeof(double), typeof(Knob),
        new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnVisualChanged));

    public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(
        nameof(Minimum), typeof(double), typeof(Knob), new PropertyMetadata(0.0, OnVisualChanged));

    public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
        nameof(Maximum), typeof(double), typeof(Knob), new PropertyMetadata(100.0, OnVisualChanged));

    public static readonly DependencyProperty StepProperty = DependencyProperty.Register(
        nameof(Step), typeof(double), typeof(Knob), new PropertyMetadata(1.0));

    public static readonly DependencyProperty StartAngleProperty = DependencyProperty.Register(
        nameof(StartAngle), typeof(double), typeof(Knob), new PropertyMetadata(-135.0, OnVisualChanged));

    public static readonly DependencyProperty SweepAngleProperty = DependencyProperty.Register(
        nameof(SweepAngle), typeof(double), typeof(Knob), new PropertyMetadata(270.0, OnVisualChanged));

    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title), typeof(string), typeof(Knob), new PropertyMetadata(string.Empty, OnVisualChanged));

    public double Value { get => (double)GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    public double Minimum { get => (double)GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }
    public double Maximum { get => (double)GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
    public double Step { get => (double)GetValue(StepProperty); set => SetValue(StepProperty, value); }
    public double StartAngle { get => (double)GetValue(StartAngleProperty); set => SetValue(StartAngleProperty, value); }
    public double SweepAngle { get => (double)GetValue(SweepAngleProperty); set => SetValue(SweepAngleProperty, value); }
    public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }

    private static void OnVisualChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => ((Knob)d).UpdateVisual();

    private void OnMouseWheel(object sender, MouseWheelEventArgs e)
    {
        double next = Value + (e.Delta > 0 ? Step : -Step);
        Value = Math.Clamp(next, Minimum, Maximum);
        e.Handled = true;
    }

    private void UpdateVisual()
    {
        IndicatorRotation.Angle = GaugeMath.NeedleAngle(Value, Minimum, Maximum, StartAngle, SweepAngle);
        ValueText.Text = Value.ToString("F0");
        TitleText.Text = Title;
    }
}
