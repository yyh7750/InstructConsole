using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace InstructConsole.Controls.Selector;

/// <summary>
/// 다위치 선택 스위치. 원본 OLE <c>CSelector</c> 의 WPF 대체.
/// <see cref="Items"/> 위치 중 <see cref="SelectedIndex"/> 를 바늘로 가리키며, 클릭하면 다음 위치로 순환한다.
/// </summary>
public partial class Selector : UserControl
{
    public Selector()
    {
        InitializeComponent();
        MouseLeftButtonUp += OnClick;
        UpdateVisual();
    }

    public static readonly DependencyProperty ItemsProperty = DependencyProperty.Register(
        nameof(Items), typeof(IReadOnlyList<string>), typeof(Selector),
        new PropertyMetadata(null, OnVisualChanged));

    public static readonly DependencyProperty SelectedIndexProperty = DependencyProperty.Register(
        nameof(SelectedIndex), typeof(int), typeof(Selector),
        new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnVisualChanged));

    public static readonly DependencyProperty StartAngleProperty = DependencyProperty.Register(
        nameof(StartAngle), typeof(double), typeof(Selector), new PropertyMetadata(-90.0, OnVisualChanged));

    public static readonly DependencyProperty SweepAngleProperty = DependencyProperty.Register(
        nameof(SweepAngle), typeof(double), typeof(Selector), new PropertyMetadata(180.0, OnVisualChanged));

    /// <summary>선택 위치 캡션 목록.</summary>
    public IReadOnlyList<string>? Items
    {
        get => (IReadOnlyList<string>?)GetValue(ItemsProperty);
        set => SetValue(ItemsProperty, value);
    }

    /// <summary>현재 선택 위치 인덱스.</summary>
    public int SelectedIndex { get => (int)GetValue(SelectedIndexProperty); set => SetValue(SelectedIndexProperty, value); }

    public double StartAngle { get => (double)GetValue(StartAngleProperty); set => SetValue(StartAngleProperty, value); }
    public double SweepAngle { get => (double)GetValue(SweepAngleProperty); set => SetValue(SweepAngleProperty, value); }

    private static void OnVisualChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => ((Selector)d).UpdateVisual();

    private void OnClick(object sender, MouseButtonEventArgs e)
    {
        int count = Items?.Count ?? 0;
        if (count > 0)
        {
            SelectedIndex = (SelectedIndex + 1) % count;   // 다음 위치로 순환
        }
    }

    private void UpdateVisual()
    {
        int count = Items?.Count ?? 0;
        PointerRotation.Angle = GaugeMath.NeedleAngle(SelectedIndex, 0, count - 1, StartAngle, SweepAngle);
        Caption.Text = Items is not null && SelectedIndex >= 0 && SelectedIndex < count ? Items[SelectedIndex] : string.Empty;
    }
}
