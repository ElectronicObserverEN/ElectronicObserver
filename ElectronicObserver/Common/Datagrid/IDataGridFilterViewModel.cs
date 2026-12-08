using System.ComponentModel;

namespace ElectronicObserver.Common.Datagrid;

public interface IDataGridFilterViewModel<in T> : INotifyPropertyChanged
{
	bool MatchesFilter(T item);
}
