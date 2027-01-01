using CommunityToolkit.Mvvm.ComponentModel;
using ElectronicObserver.Avalonia.Behaviors.PersistentColumns;

namespace ElectronicObserver.Avalonia.Controls.DataGrid.ColumnSelector;

public sealed partial class ColumnViewModel(ColumnModel columnModel) : ObservableObject
{
	public ColumnModel ColumnModel { get; } = columnModel;

	[ObservableProperty] public partial bool IsVisible { get; set; } = columnModel.IsVisible;
	[ObservableProperty] public partial string Header { get; set; } = columnModel.Header;

	public void SaveChanges()
	{
		ColumnModel.IsVisible = IsVisible;
	}
}
