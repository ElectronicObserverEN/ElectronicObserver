using ElectronicObserver.Avalonia.QuestTrackerManager2.Tasks;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Tasks.BattleNodeId;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Tasks.BossKill;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Tasks.EquipmentCardTypeScrap;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Tasks.EquipmentCategoryScrap;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Tasks.EquipmentIconTypeScrap;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Tasks.EquipmentScrap;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Tasks.Expedition;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Tasks.MapFirstClear;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Tasks.NodeReach;

namespace ElectronicObserver.Avalonia.QuestTrackerManager2;

public class TaskComparer : IComparer<TaskViewModel?>
{
	public int Compare(TaskViewModel? x, TaskViewModel? y)
	{
		if (x is null) return 1;
		if (y is null) return -1;

		if (x.TaskOrder() > y.TaskOrder()) return 1;
		if (x.TaskOrder() < y.TaskOrder()) return -1;

		if (x is BattleNodeIdTaskViewModel a1 && y is BattleNodeIdTaskViewModel b1) return Compare(a1, b1);
		if (x is BossKillTaskViewModel a0 && y is BossKillTaskViewModel b0) return Compare(a0, b0);
		if (x is NodeReachTaskViewModel a2 && y is NodeReachTaskViewModel b2) return Compare(a2, b2);
		if (x is MapFirstClearTaskViewModel a3 && y is MapFirstClearTaskViewModel b3) return Compare(a3, b3);
		if (x is ExpeditionTaskViewModel a5 && y is ExpeditionTaskViewModel b5) return Compare(a5, b5);
		if (x is EquipmentScrapTaskViewModel a6 && y is EquipmentScrapTaskViewModel b6) return Compare(a6, b6);
		if (x is EquipmentCategoryScrapTaskViewModel a7 && y is EquipmentCategoryScrapTaskViewModel b7) return Compare(a7, b7);
		if (x is EquipmentCardTypeScrapTaskViewModel a8 && y is EquipmentCardTypeScrapTaskViewModel b8) return Compare(a8, b8);
		if (x is EquipmentIconTypeScrapTaskViewModel a9 && y is EquipmentIconTypeScrapTaskViewModel b9) return Compare(a9, b9);

		return 0;
	}

	private int Compare(BossKillTaskViewModel a, BossKillTaskViewModel b)
	{
		if (a.Map.AreaId < b.Map.AreaId) return -1;
		if (a.Map.AreaId > b.Map.AreaId) return 1;

		if (a.Map.InfoId < b.Map.InfoId) return -1;
		if (a.Map.InfoId > b.Map.InfoId) return 1;

		return 0;
	}

	private int Compare(BattleNodeIdTaskViewModel a, BattleNodeIdTaskViewModel b)
	{
		if (a.Map.AreaId < b.Map.AreaId) return -1;
		if (a.Map.AreaId > b.Map.AreaId) return 1;

		if (a.Map.InfoId < b.Map.InfoId) return -1;
		if (a.Map.InfoId > b.Map.InfoId) return 1;

		if (a.Name is null) return 1;
		if (b.Name is null) return -1;

		return string.Compare(a.Name, b.Name, StringComparison.Ordinal);
	}

	private int Compare(NodeReachTaskViewModel a, NodeReachTaskViewModel b)
	{
		if (a.Map.AreaId < b.Map.AreaId) return -1;
		if (a.Map.AreaId > b.Map.AreaId) return 1;

		if (a.Map.InfoId < b.Map.InfoId) return -1;
		if (a.Map.InfoId > b.Map.InfoId) return 1;

		if (a.Name is null) return 1;
		if (b.Name is null) return -1;

		return string.Compare(a.Name, b.Name, StringComparison.Ordinal);
	}

	private int Compare(MapFirstClearTaskViewModel a, MapFirstClearTaskViewModel b)
	{
		if (a.Map.AreaId < b.Map.AreaId) return -1;
		if (a.Map.AreaId > b.Map.AreaId) return 1;

		if (a.Map.InfoId < b.Map.InfoId) return -1;
		if (a.Map.InfoId > b.Map.InfoId) return 1;

		return 0;
	}

	private int Compare(ExpeditionTaskViewModel a, ExpeditionTaskViewModel b)
	{
		List<int> expeditionOrder =
		[
			1,
			2,
			3,
			4,
			5,
			6,
			7,
			8,
			100,
			101,
			102,
			103,
			104,
			105,
			9,
			10,
			11,
			12,
			13,
			14,
			15,
			16,
			110,
			111,
			112,
			113,
			114,
			115,
			17,
			18,
			19,
			20,
			21,
			22,
			23,
			24,
			41,
			42,
			43,
			44,
			45,
			46,
			25,
			26,
			27,
			28,
			29,
			30,
			31,
			32,
			131,
			132,
			133,
			33,
			34,
			35,
			36,
			37,
			38,
			39,
			40,
			141,
			142,
		];

		if (!expeditionOrder.Contains(a.Model.ExpeditionId)) return 1;
		if (!expeditionOrder.Contains(b.Model.ExpeditionId)) return -1;

		return expeditionOrder.IndexOf(a.Model.ExpeditionId) - expeditionOrder.IndexOf(b.Model.ExpeditionId);
	}

	private int Compare(EquipmentScrapTaskViewModel a, EquipmentScrapTaskViewModel b)
	{
		if (a.Model.Id < b.Model.Id) return -1;
		if (a.Model.Id > b.Model.Id) return 1;

		return 0;
	}

	private int Compare(EquipmentCategoryScrapTaskViewModel a, EquipmentCategoryScrapTaskViewModel b)
	{
		if (a.Category < b.Category) return -1;
		if (a.Category > b.Category) return 1;

		return 0;
	}

	private int Compare(EquipmentCardTypeScrapTaskViewModel a, EquipmentCardTypeScrapTaskViewModel b)
	{
		if (a.CardType < b.CardType) return -1;
		if (a.CardType > b.CardType) return 1;

		return 0;
	}

	private int Compare(EquipmentIconTypeScrapTaskViewModel a, EquipmentIconTypeScrapTaskViewModel b)
	{
		if (a.IconType < b.IconType) return -1;
		if (a.IconType > b.IconType) return 1;

		return 0;
	}
}
