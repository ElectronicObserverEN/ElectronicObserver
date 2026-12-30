using CommunityToolkit.Mvvm.ComponentModel;
using ElectronicObserver.Avalonia.Controls.DataGrid;

namespace ElectronicObserver.Avalonia.Views.Quest;

public sealed partial class QuestFilterViewModel : ObservableObject, IDataGridFilterViewModel<QuestItemViewModel>
{
	[ObservableProperty] public partial string? Search { get; set; }
	[ObservableProperty] public partial bool ShowRunningOnly { get; set; } = true;
	[ObservableProperty] public partial bool ShowOnce { get; set; } = true;
	[ObservableProperty] public partial bool ShowDaily { get; set; } = true;
	[ObservableProperty] public partial bool ShowWeekly { get; set; } = true;
	[ObservableProperty] public partial bool ShowMonthly { get; set; } = true;
	[ObservableProperty] public partial bool ShowOther { get; set; } = true;

	public bool MatchesFilter(QuestItemViewModel quest)
	{
		if (ShowRunningOnly && quest.QuestState is not (2 or 3)) return false;
		
		if (quest.QuestType is 1 && !ShowDaily) return false;
		if (quest.QuestType is 2 && !ShowWeekly) return false;
		if (quest.QuestType is 3 && !ShowMonthly) return false;
		if (quest.QuestType is 4 && !ShowOnce) return false;

		if (quest.QuestType is 5)
		{
			if (quest.QuestId is 211 or 212)
			{
				// 空母3か輸送5
				if (!ShowDaily) return false;
			}
			else
			{
				if (!ShowOther) return false;
			}
		}

		if (string.IsNullOrEmpty(Search)) return true;

		return quest.NameToolTip?.Contains(Search, StringComparison.OrdinalIgnoreCase) ?? false;
	}
}
