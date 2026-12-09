using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using ElectronicObserver.Core.Types;

namespace ElectronicObserver.Avalonia.Controls;

public partial class EquipmentIcon : UserControl
{
	public static readonly StyledProperty<EquipmentIconType> IconTypeProperty =
		AvaloniaProperty.Register<EquipmentIcon, EquipmentIconType>(nameof(IconType), defaultBindingMode: BindingMode.OneWay);

	public EquipmentIconType IconType
	{
		get => GetValue(IconTypeProperty);
		set => SetValue(IconTypeProperty, value);
	}

	public EquipmentIcon()
	{
		InitializeComponent();
		_ = UpdateIcon();
	}

	/// <inheritdoc />
	protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
	{
		if (change.Sender is EquipmentIcon)
		{
			_ = UpdateIcon();
		}

		base.OnPropertyChanged(change);
	}

	private async Task UpdateIcon()
	{
		EquipmentIconImage?.Source = await AssetLoader.GetEquipmentAsset(IconType);
	}
}
