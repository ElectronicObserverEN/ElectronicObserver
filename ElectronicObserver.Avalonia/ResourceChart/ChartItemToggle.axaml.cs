using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Media;

namespace ElectronicObserver.Avalonia.ResourceChart;

public partial class ChartItemToggle : UserControl
{
	public static readonly StyledProperty<bool> IsCheckedProperty =
		AvaloniaProperty.Register<ChartItemToggle, bool>(nameof(IsChecked),
			defaultBindingMode: BindingMode.TwoWay);

	public bool IsChecked
	{
		get => GetValue(IsCheckedProperty);
		set => SetValue(IsCheckedProperty, value);
	}
	
	public static readonly StyledProperty<string?> TextProperty =
		AvaloniaProperty.Register<ChartItemToggle, string?>(nameof(Text));
	
	public string? Text
	{
		get => GetValue(TextProperty);
		set => SetValue(TextProperty, value);
	}
	
	public static readonly StyledProperty<Brush> ColorProperty =
		AvaloniaProperty.Register<ChartItemToggle, Brush>(nameof(Color));
	
	public Brush Color
	{
		get => GetValue(ColorProperty);
		set => SetValue(ColorProperty, value);
	}
	
	public ChartItemToggle()
	{
		InitializeComponent();
	}

	private void UIElement_OnPreviewMouseDown(object? sender, PointerPressedEventArgs e)
	{
		IsChecked = !IsChecked;
	}
}
