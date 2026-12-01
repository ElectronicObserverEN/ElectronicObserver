using ElectronicObserver.Avalonia.QuestTrackerManager2.Tasks;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Tasks.BattleNodeId;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Tasks.BossKill;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Tasks.EquipmentCardTypeScrap;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Tasks.EquipmentCategoryScrap;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Tasks.EquipmentIconTypeScrap;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Tasks.EquipmentScrap;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Tasks.Exercise;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Tasks.Expedition;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Tasks.MapFirstClear;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Tasks.NodeReach;

namespace ElectronicObserver.Avalonia.QuestTrackerManager2;

public static class QuestTrackerManagerExtensions
{
	private static TaskComparer TaskComparer => field ??= new();

	extension(IEnumerable<TrackerViewModelV2> trackers)
	{
		public IEnumerable<TrackerViewModelV2> SortTrackers()
		{
			trackers = trackers.OrderBy(t => t.QuestId).ToList();

			foreach (TrackerViewModelV2 tracker in trackers)
			{
				List<TaskViewModel?> tasks = [.. tracker.Tasks];
				tasks.Sort(TaskComparer);
				tracker.Tasks.Clear();

				foreach (TaskViewModel? task in tasks)
				{
					tracker.Tasks.Add(task);
				}
			}

			return trackers;
		}
	}

	extension(TaskViewModel? task)
	{
		public int TaskOrder() => task switch
		{
			BossKillTaskViewModel => 0,
			BattleNodeIdTaskViewModel => 0,
			NodeReachTaskViewModel => 2,
			MapFirstClearTaskViewModel => 3,

			ExerciseTaskViewModel => 4,

			ExpeditionTaskViewModel => 5,

			EquipmentScrapTaskViewModel => 6,
			EquipmentCategoryScrapTaskViewModel => 7,
			EquipmentCardTypeScrapTaskViewModel => 8,
			EquipmentIconTypeScrapTaskViewModel => 9,

			_ => 9999
		};
	}
}
