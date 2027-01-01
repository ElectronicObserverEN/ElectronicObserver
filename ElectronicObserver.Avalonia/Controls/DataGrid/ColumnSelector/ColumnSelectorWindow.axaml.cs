using System.ComponentModel;
using Avalonia.Controls;

namespace ElectronicObserver.Avalonia.Controls.DataGrid.ColumnSelector;

public sealed partial class ColumnSelectorWindow : Window
{
	private ColumnSelectorViewModel ViewModel { get; set; }
	
	public ColumnSelectorWindow(ColumnSelectorViewModel viewModel)
	{
		ViewModel = viewModel;
		DataContext = ViewModel;
		
		InitializeComponent();
		
		ViewModel.PropertyChanged += DialogResultChanged;
	}

	private void DialogResultChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName is not nameof(ColumnSelectorViewModel.DialogResult)) return;
		
		Close();
	}

	/// <inheritdoc />
	protected override void OnClosing(WindowClosingEventArgs e)
	{
		ViewModel.PropertyChanged -= DialogResultChanged;
		
		base.OnClosing(e);
	}
}
