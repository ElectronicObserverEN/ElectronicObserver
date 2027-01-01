using System.ComponentModel;

namespace ElectronicObserver.Avalonia.Controls.DataGrid;

public interface IDataGridFilterViewModel<in T> : INotifyPropertyChanged
{
	bool MatchesFilter(T item);
}
