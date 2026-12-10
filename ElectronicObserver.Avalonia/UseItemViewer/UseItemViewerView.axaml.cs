using Avalonia.Controls;
using ElectronicObserver.Avalonia.Controls;

namespace ElectronicObserver.Avalonia.UseItemViewer;

public partial class UseItemViewerView : UserControl
{
	public UseItemViewerView()
	{
		InitializeComponent();
		_ = UpdateImage();
	}

	private async Task UpdateImage()
	{
		StandardInventoryImage.Source = await AssetLoader.GetIListAsset(IListId.StandardInventory);
		ExpandedInventoryImage.Source = await AssetLoader.GetIListAsset(IListId.ExpandedInventory);
	}
}
