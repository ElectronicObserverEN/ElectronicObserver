using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using ElectronicObserver.Core.Types;

namespace ElectronicObserver.Avalonia.Controls;

public partial class UseItemIcon : UserControl
{
	public static readonly StyledProperty<UseItemId> IconTypeProperty =
		AvaloniaProperty.Register<UseItemIcon, UseItemId>(nameof(IconType), defaultBindingMode: BindingMode.OneWay);

	public UseItemId IconType
	{
		get => GetValue(IconTypeProperty);
		set => SetValue(IconTypeProperty, value);
	}

	public UseItemIcon()
	{
		InitializeComponent();
		_ = UpdateIcon();
	}

	/// <inheritdoc />
	protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
	{
		if (change.Property == IconTypeProperty)
		{
			_ = UpdateIcon();
		}

		base.OnPropertyChanged(change);
	}

	private async Task UpdateIcon()
	{
		UseItemIconImage.Source = await AssetLoader.GetUseItemAsset(IconType);
	}
}
