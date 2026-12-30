using System.Collections.Generic;
using System.Linq;
using ElectronicObserver.Avalonia.QuestTrackerManager2;
using ElectronicObserver.Core;
using ElectronicObserver.Data;
using ElectronicObserver.Data.Quest;

namespace ElectronicObserver.Window.Dialog.QuestTrackerManager;

public sealed class QuestProviderAdapter : IQuestProvider
{
	public IQuestData? TryGetQuest(int questId)
		=> KCDatabase.Instance.Quest.Quests.TryGetValue(questId, out QuestData quest) switch
		{
			true => quest,
			_ => null
		};

	// Deferred on purpose: quests are only populated once the game data has actually loaded,
	// which can happen well after this is first accessed.
	public IEnumerable<IQuestData> GetAllQuests() => KCDatabase.Instance.Quest.Quests.Values;

	public void NotifyQuestUpdated() => KCDatabase.Instance.Quest.OnQuestUpdated();

	public QuestDetails GetQuestDetails(int questId)
	{
		ProgressData? progress = KCDatabase.Instance.QuestProgress[questId];
		ITrackerViewModel? tracker =
			KCDatabase.Instance.QuestTrackerManager.GetTrackerById(questId)
			?? KCDatabase.Instance.SystemQuestTrackerManager.GetTrackerById(questId);

		return new()
		{
			ClearCondition = progress?.GetClearCondition() ?? tracker?.ClearCondition,
			ConditionDisplay = tracker?.ConditionDisplay,
			EndTime = KCDatabase.Instance.Quest[questId]?.GetEndDateTime(),
			ProgressDisplay = tracker switch
			{
				{ TaskCount: > 0 } => tracker.ProgressDisplay(),
				_ => progress?.ToString(),
			},
			ProgressPercentage = tracker switch
			{
				{ TaskCount: > 0 } => tracker.Progress(),
				_ => progress?.ProgressPercentage,
			},
			ConditionDetails = GetConditionMetadata(questId, progress, tracker),
		};
	}

	private List<QuestConditionDetails> GetConditionMetadata(int questId, ProgressData? progress, ITrackerViewModel? tracker)
	{
		if (tracker is not null)
		{
			// avoid showing checkmark if there's no condition
			// this is mainly to avoid confusion with scrap quests where we can't verify the condition
			// like when it requires a specific equipment equipped on a specific ship
			if (tracker.HasCondition)
			{
				return KCDatabase.Instance.Fleet.Fleets.Values
					.OrderBy(f => f.FleetID)
					.Select(f => new QuestConditionDetails
					{
						Fleet = f,
						Matches = tracker.ConditionMet(f),
						HasUnknownCondition = tracker.HasUnknownCondition,
					})
					.ToList();
			}
			else
			{
				return [];
			}
		}
		else if (progress is ProgressAGo or ProgressBattle or ProgressSlaughter or ProgressSpecialBattle or ProgressMultiBattle)
		{
			// this is only meant for battle tasks, so if a condition doesn't exist
			// we assume that there's no condition, so always true
			return KCDatabase.Instance.Fleet.Fleets.Values
				.OrderBy(f => f.FleetID)
				.Select(f => new QuestConditionDetails
				{
					Fleet = f,
					Matches = QuestConditions.MatchesCondition(questId, f) ?? true,
					HasUnknownCondition = null,
				})
				.ToList();
		}
		else if (progress is ProgressPractice practice)
		{
			return KCDatabase.Instance.Fleet.Fleets.Values
				.OrderBy(f => f.FleetID)
				.Select(f => new QuestConditionDetails
				{
					Fleet = f,
					Matches = practice.MeetsSpecialRequirements(questId, f),
					HasUnknownCondition = null,
				})
				.ToList();
		}

		return [];
	}
}
