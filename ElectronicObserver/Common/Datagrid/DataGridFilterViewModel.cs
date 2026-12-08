using System.ComponentModel;

namespace ElectronicObserver.Common.Datagrid;

public interface DataGridFilterViewModel<T> : INotifyPropertyChanged
{
	bool MatchesFilter(T item);
}
