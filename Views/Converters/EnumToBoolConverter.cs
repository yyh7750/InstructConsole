using System;
using System.Globalization;
using System.Windows.Data;

namespace InstructConsole.Views.Converters;

/// <summary>
/// 열거형 값과 bool(RadioButton IsChecked) 사이의 변환기.
/// ConverterParameter 로 대상 열거형 값을 전달한다.
/// </summary>
[ValueConversion(typeof(Enum), typeof(bool))]
public sealed class EnumToBoolConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value?.Equals(parameter) == true;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is true ? parameter : Binding.DoNothing;
}
