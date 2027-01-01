using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HanumanInstitute.MvvmDialogs;

namespace ElectronicObserver.Avalonia.Controls.DataGrid.ColumnSelector;

public sealed partial class ColumnSelectorViewModel : ObservableObject, IModalDialogViewModel, ICloseable
{
	public required List<ColumnViewModel> Columns { get; init; }
	[ObservableProperty] public partial int? FrozenColumns { get; set; }

	/// <inheritdoc />
	[ObservableProperty] public partial bool? DialogResult { get; set; }

	/// <inheritdoc />
	public event EventHandler? RequestClose;

	[RelayCommand]
	private void Ok()
	{
		DialogResult = true;
		
		Close();
	}

	[RelayCommand]
	private void Cancel()
	{
		DialogResult = false;
		
		Close();
	}

	private void Close()
	{
		// https://github.com/AvaloniaUI/Avalonia/issues/16199#issuecomment-2244891047
		Dispatcher.UIThread.Post(() => RequestClose?.Invoke(this, EventArgs.Empty));
	}
}
