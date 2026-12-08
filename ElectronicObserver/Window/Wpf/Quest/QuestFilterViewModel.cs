using System;
using CommunityToolkit.Mvvm.ComponentModel;
using ElectronicObserver.Common.Datagrid;

namespace ElectronicObserver.Window.Wpf.Quest;

public sealed partial class QuestFilterViewModel : ObservableObject, IDataGridFilterViewModel<QuestItemViewModel>
{
	[ObservableProperty] public partial string? Search { get; set; }

	public bool MatchesFilter(QuestItemViewModel quest)
	{
		if (string.IsNullOrEmpty(Search)) return true;

		return quest.QuestView_NameToolTip?.Contains(Search, StringComparison.OrdinalIgnoreCase) ?? false;
	}
}
