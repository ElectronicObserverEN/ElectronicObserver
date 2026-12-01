using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ElectronicObserver.Avalonia.Dialogs.ShipSelector;
using ElectronicObserver.Avalonia.QuestTrackerManager2;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Tasks;
using ElectronicObserver.Core.Types;
using ElectronicObserver.Core.Types.Quests;
using ElectronicObserver.Data;
using ElectronicObserver.Window.Dialog.QuestTrackerManager.Enums;
using ElectronicObserver.Window.Dialog.QuestTrackerManager.Models.Tasks;
using ElectronicObserver.Window.Dialog.QuestTrackerManager.ViewModels.Conditions;
using ElectronicObserver.Window.Dialog.QuestTrackerManager.ViewModels.Tasks;
using MessagePack;

namespace ElectronicObserver.Window.Dialog.QuestTrackerManager.ViewModels;

public partial class TrackerViewModel : ObservableObject, ITrackerViewModel
{
	public List<QuestTaskType> TaskTypes { get; }
	public QuestTaskType TaskTypeType { get; set; } = QuestTaskType.BossKill;

	// when this was an IEnumerable, the call from FormQuest to ProgressDisplay caused
	// exponential NotifyPropertyChange events from the changed value (x2 each time)
	public List<IQuestTaskViewModel?> Tasks { get; set; }
	public GroupConditionViewModel GroupConditions { get; }

	public bool ShowDetails { get; set; }

	public Models.TrackerModel Model { get; }

	public int TaskCount => Tasks.Count;

	public string Display => string.Join(" \n", Tasks.Select(t => t?.Display));

	public string ClearCondition => string.Join(" \n", Tasks.Select(t => t?.ClearCondition));
	public string ConditionDisplay => GroupConditions.Display;
	public bool HasUnknownCondition => false;
	public bool HasUnknownTask => false;
	public bool HasCondition => true;

	public int QuestId => Model.Quest.Id;
	public string Title => Model.Quest.Name;
	public string? Description => Model.Quest.Description;
	public QuestCategory QuestCategory => Model.Quest.Category;
	public int State => Model.Quest.State;
	public QuestResetType QuestResetType => Model.Quest.ResetType;

	public TrackerViewModel(Models.TrackerModel model, ShipSelectorFactory shipSelectorFactory)
	{
		Model = model;
		Tasks = MakeTasks();
		GroupConditions = new(Model.Conditions, shipSelectorFactory) { CanBeRemoved = false };

		TaskTypes = [.. Enum.GetValues<QuestTaskType>()];
		Model.PropertyChanged += (_, e) =>
		{
			if (e.PropertyName is not nameof(Model.Quest.Id)) return;

			OnPropertyChanged(nameof(Title));
			OnPropertyChanged(nameof(Description));
		};

		Model.Tasks.CollectionChanged += (_, _) =>
		{
			Tasks = MakeTasks();
			KCDatabase.Instance.Quest.OnQuestUpdated();
		};
	}

	private List<IQuestTaskViewModel?> MakeTasks() => [.. Model.Tasks.Select(MakeTaskViewModel)];

	private static IQuestTaskViewModel? MakeTaskViewModel(IQuestTask? task) => task switch
	{
		BossKillTaskModel b => new BossKillTaskViewModel(b),
		ExpeditionTaskModel e => new ExpeditionTaskViewModel(e),
		BattleNodeIdTaskModel b => new BattleNodeIdTaskViewModel(b),
		EquipmentScrapTaskModel e => new EquipmentScrapTaskViewModel(e),
		EquipmentCategoryScrapTaskModel e => new EquipmentCategoryScrapTaskViewModel(e),
		EquipmentCardTypeScrapTaskModel e => new EquipmentCardTypeScrapTaskViewModel(e),
		EquipmentIconTypeScrapTaskModel e => new EquipmentIconTypeScrapTaskViewModel(e),
		NodeReachTaskModel n => new NodeReachTaskViewModel(n),
		MapFirstClearTaskModel m => new MapFirstClearTaskViewModel(m),
		ExerciseTaskModel e => new ExerciseTaskViewModel(e),
		_ => null,
	};

	[RelayCommand]
	private void AddTask()
	{
		Model.Tasks.Add(TaskTypeType switch
		{
			QuestTaskType.BossKill => new BossKillTaskModel(),
			QuestTaskType.Expedition => new ExpeditionTaskModel(),
			QuestTaskType.BattleNodeId => new BattleNodeIdTaskModel(),
			QuestTaskType.World5Map6Boss1 => new BattleNodeIdTaskModel
			{
				Map = new(5, 6),
				Name = "-1",
				NodeIds = [11],
			},
			QuestTaskType.World5Map6Boss2 => new BattleNodeIdTaskModel
			{
				Map = new(5, 6),
				Name = "-2",
				NodeIds = [27],
			},
			QuestTaskType.World5Map6Boss3 => new BattleNodeIdTaskModel
			{
				Map = new(5, 6),
				Name = "-3",
				NodeIds = [43],
			},
			QuestTaskType.World7Map2Boss1 => new BattleNodeIdTaskModel
			{
				Map = new(7, 2),
				Name = "-1",
				NodeIds = [7],
			},
			QuestTaskType.World7Map2Boss2 => new BattleNodeIdTaskModel
			{
				Map = new(7, 2),
				Name = "-2",
				NodeIds = [15],
			},
			QuestTaskType.World7Map3Boss1 => new BattleNodeIdTaskModel
			{
				Map = new(7, 3),
				Name = "-1",
				NodeIds = [5, 8],
			},
			QuestTaskType.World7Map3Boss2 => new BattleNodeIdTaskModel
			{
				Map = new(7, 3),
				Name = "-2",
				NodeIds = [18, 23, 24, 25],
			},
			QuestTaskType.World7Map5Boss1 => new BattleNodeIdTaskModel
			{
				Map = new(7, 5),
				Name = "-1",
				NodeIds = [11],
			},
			QuestTaskType.World7Map5Boss2 => new BattleNodeIdTaskModel
			{
				Map = new(7, 5),
				Name = "-2",
				NodeIds = [19],
			},
			QuestTaskType.World7Map5Boss3 => new BattleNodeIdTaskModel
			{
				Map = new(7, 5),
				Name = "-3",
				NodeIds = [24, 25],
			},
			QuestTaskType.EquipmentScrap => new EquipmentScrapTaskModel(),
			QuestTaskType.EquipmentCategoryScrap => new EquipmentCategoryScrapTaskModel(),
			QuestTaskType.EquipmentCardTypeScrap => new EquipmentCardTypeScrapTaskModel(),
			QuestTaskType.EquipmentIconTypeScrap => new EquipmentIconTypeScrapTaskModel(),
			QuestTaskType.NodeReach => new NodeReachTaskModel(),
			QuestTaskType.MapFirstClear => new MapFirstClearTaskModel(),
			QuestTaskType.Exercise => new ExerciseTaskModel(),
			QuestTaskType.World1Map6ResourceNode => new NodeReachTaskModel
			{
				Map = new(1, 6),
				Name = "N",
				NodeIds = [14, 17],
			},
			
			_ => null,
		});
	}

	[RelayCommand]
	private void RemoveTask(IQuestTask? task)
	{
		if (task is null) return;

		Model.Tasks.Remove(task);
	}

	[RelayCommand]
	private void CopyTracker()
	{
		Clipboard.SetDataObject(SerializeTracker());
	}

	public string SerializeTracker()
	{
		List<Models.TrackerModel> trackers = [Model];
		byte[] data = MessagePackSerializer.Serialize(trackers.SortTrackers());
		return MessagePackSerializer.ConvertToJson(data);
	}

	private BattleRank FromString(string rank) => rank.ToUpper() switch
	{
		"E" => BattleRank.E,
		"D" => BattleRank.D,
		"C" => BattleRank.C,
		"B" => BattleRank.B,
		"A" => BattleRank.A,
		"S" => BattleRank.S,
		"SS" => BattleRank.SS,
		_ => BattleRank.Any,
	};

	public bool ConditionMet(IFleetData fleet) => GroupConditions.ConditionMet(fleet);

	public void Increment(IFleetData fleet, string resultRank, int compassMapAreaId, int compassMapInfoId, int nodeId)
	{
		if (!GroupConditions.ConditionMet(fleet)) return;

		foreach (BattleNodeIdTaskViewModel task in Tasks.OfType<BattleNodeIdTaskViewModel>())
		{
			task.Increment(FromString(resultRank), compassMapAreaId, compassMapInfoId, nodeId);
		}
	}

	public void Increment(IFleetData fleet, string resultRank, int compassMapAreaId, int compassMapInfoId)
	{
		if (!GroupConditions.ConditionMet(fleet)) return;

		foreach (BossKillTaskViewModel task in Tasks.OfType<BossKillTaskViewModel>())
		{
			task.Increment(FromString(resultRank), compassMapAreaId, compassMapInfoId);
		}
	}

	public void Increment(IFleetData fleet, int areaId)
	{
		if (!GroupConditions.ConditionMet(fleet)) return;

		foreach (ExpeditionTaskViewModel task in Tasks.OfType<ExpeditionTaskViewModel>())
		{
			task.Increment(areaId);
		}
	}

	public void Increment(IEnumerable<EquipmentId> ids)
	{
		foreach (EquipmentScrapTaskViewModel task in Tasks.OfType<EquipmentScrapTaskViewModel>())
		{
			task.Increment(ids);
		}
	}

	public void Increment(IEnumerable<EquipmentTypes> categories)
	{
		foreach (EquipmentCategoryScrapTaskViewModel task in Tasks.OfType<EquipmentCategoryScrapTaskViewModel>())
		{
			task.Increment(categories);
		}
	}

	public void Increment(IEnumerable<EquipmentCardType> cardTypes)
	{
		foreach (EquipmentCardTypeScrapTaskViewModel task in Tasks.OfType<EquipmentCardTypeScrapTaskViewModel>())
		{
			task.Increment(cardTypes);
		}
	}

	public void Increment(IEnumerable<EquipmentIconType> iconTypes)
	{
		foreach (EquipmentIconTypeScrapTaskViewModel task in Tasks.OfType<EquipmentIconTypeScrapTaskViewModel>())
		{
			task.Increment(iconTypes);
		}
	}

	public void Increment(IFleetData fleet, int compassMapAreaId, int compassMapInfoId, int nodeId)
	{
		if (!GroupConditions.ConditionMet(fleet)) return;

		foreach (NodeReachTaskViewModel task in Tasks.OfType<NodeReachTaskViewModel>())
		{
			task.Increment(compassMapAreaId, compassMapInfoId, nodeId);
		}
	}

	public void Increment(IFleetData fleet, int compassMapAreaId, int compassMapInfoId)
	{
		if (!GroupConditions.ConditionMet(fleet)) return;

		foreach (MapFirstClearTaskViewModel task in Tasks.OfType<MapFirstClearTaskViewModel>())
		{
			task.Increment(compassMapAreaId, compassMapInfoId);
		}
	}

	public void Increment(IFleetData fleet, string winRank)
	{
		if (!GroupConditions.ConditionMet(fleet)) return;

		foreach (ExerciseTaskViewModel task in Tasks.OfType<ExerciseTaskViewModel>())
		{
			task.Increment(FromString(winRank));
		}
	}

	public void ResetTaskProgress()
	{
		foreach (IQuestTask? task in Model.Tasks)
		{
			if (task is null) continue;

			task.Progress = 0;
		}
	}

	public void SetProgress(IEnumerable<int> progresses)
	{
		foreach ((IQuestTask? task, int progress) in Model.Tasks.Zip(progresses, (t, p) => (t, p)))
		{
			if (task is null) continue;

			task.Progress = progress;
		}
	}

	public IEnumerable<int> GetProgress()
	{
		return Model.Tasks.Select(t => t?.Progress ?? 0);
	}
}
