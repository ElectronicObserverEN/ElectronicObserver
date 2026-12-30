using ElectronicObserver.Core;

namespace ElectronicObserver.Avalonia.Views.Quest;

public class QuestItemViewModel(IQuestData quest)
{
	private IQuestData Quest { get; } = quest;

	public int QuestId => Quest.QuestID;
	public int QuestState => Quest.State;
	public int QuestType => Quest.Type;
	public int QuestLabelType => Quest.LabelType;
	public string QuestCode => Quest.Code;
	public string QuestName => Quest.Name;
	public string QuestDescription => Quest.Description;
	
	public int QuestPage { get; init; }

	public bool? State { get; init; }
	public required string StateToolTip { get; init; }

	public QuestCategory Category { get; init; }
	
	public string? NameToolTip { get; set; }
	public string? NameToolTipExtra { get; set; }

	public double Progress { get; set; }
	public string? ProgressText { get; set; }
	public string? ProgressToolTip { get; set; }

	public bool? MatchesCondition { get; set; }
	public string? MatchesConditionToolTip { get; set; }

	public int MatchesConditionSort => MatchesCondition switch
	{
		null => 3,
		true => 2,
		false => 1,
	};

}
