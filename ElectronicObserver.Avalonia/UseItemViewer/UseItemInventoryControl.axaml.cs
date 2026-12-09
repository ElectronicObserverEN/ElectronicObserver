using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using ElectronicObserver.Avalonia.Controls;

namespace ElectronicObserver.Avalonia.UseItemViewer;

public partial class UseItemInventoryControl : UserControl
{
	public static readonly StyledProperty<UseItem?> UseItemProperty =
		AvaloniaProperty.Register<UseItemInventoryControl, UseItem?>(nameof(UseItem),
			defaultBindingMode: BindingMode.OneWay);

	public UseItem? UseItem
	{
		get => GetValue(UseItemProperty);
		set => SetValue(UseItemProperty, value);
	}

	public UseItemInventoryControl()
	{
		InitializeComponent();
		_ = UpdateIcon();
	}

	/// <inheritdoc />
	protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
	{
		if (change.Property == UseItemProperty)
		{
			_ = UpdateIcon();
		}

		base.OnPropertyChanged(change);
	}

	private async Task UpdateIcon()
	{
		if (UseItem is null) return;

		CountBackgroundImage.Source = UseItem.Count switch
		{
			< 100 => await AssetLoader.GetIListAsset(IListId.NumberShort),
			< 1000 => await AssetLoader.GetIListAsset(IListId.NumberMedium),
			_ => await AssetLoader.GetIListAsset(IListId.NumberLong),
		};

		NumberGrid.Height = UseItem.Count switch
		{
			< 100 => 37,
			_ => 30,
		};

		NumberGrid.Margin = UseItem.Count switch
		{
			< 100 => new Thickness(2),
			_ => new(2, 6),
		};
	}
}
