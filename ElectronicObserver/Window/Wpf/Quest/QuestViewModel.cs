using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using Avalonia.Collections;
using CommunityToolkit.Mvvm.DependencyInjection;
using CommunityToolkit.Mvvm.Input;
using DynaJson;
using ElectronicObserver.Avalonia.Behaviors.PersistentColumns;
using ElectronicObserver.Avalonia.QuestTrackerManager2;
using ElectronicObserver.Avalonia.Views.Quest;
using ElectronicObserver.Common.Datagrid;
using ElectronicObserver.Core.Services;
using ElectronicObserver.Data;
using ElectronicObserver.Data.Quest;
using ElectronicObserver.Observer;
using ElectronicObserver.Resource;
using ElectronicObserver.Utility;
using ElectronicObserver.ViewModels;
using ElectronicObserver.Window.Dialog.QuestTrackerManager;

namespace ElectronicObserver.Window.Wpf.Quest;

public partial class QuestViewModel : AnchorableViewModel
{
	public Avalonia.Views.Quest.QuestViewModel AvaloniaQuestViewModel { get; }

	private IClipboardService ClipboardService { get; }

	public QuestViewModel() : base("Quest", "Quest", IconContent.FormQuest)
	{
		ClipboardService = Ioc.Default.GetRequiredService<IClipboardService>();
		IQuestProvider questProvider = Ioc.Default.GetRequiredService<IQuestProvider>();

		AvaloniaQuestViewModel = new(ClipboardService, questProvider)
		{
			CopyUntranslatedQuestsCommand = ManuMain_QuestTranslate_ClickCommand,
			IncrementCommand = MenuProgress_Increment_ClickCommand,
			DecrementCommand = MenuProgress_Decrement_ClickCommand,
			InitializeCommand = MenuProgress_Reset_ClickCommand,
			ManageTrackerCommand = ManageTrackerCommand,
			OpenColumnSelectorCommand = OpenColumnSelectorCommand,
			SendErrorReport = ErrorReporter.SendErrorReport,
		};

		Title = GeneralRes.Quest;
		KCDatabase.Instance.Quest.QuestUpdated += Updated;
		SubscribeToApis();

		ConfigurationChanged();

		SystemEvents.SystemShuttingDown += SystemEvents_SystemShuttingDown;
		Configuration.Instance.ConfigurationChanged += ConfigurationChanged;

		AvaloniaQuestViewModel.QuestFilter.PropertyChanged += VisibleQuestsChanged;

		AvaloniaQuestViewModel.PropertyChanged += (sender, args) =>
		{
			if (args.PropertyName is not nameof(AvaloniaQuestViewModel.ShowQuestCode)) return;

			Configuration.Config.FormQuest.ShowQuestCode = AvaloniaQuestViewModel.ShowQuestCode;

			Updated();
		};

		AvaloniaQuestViewModel.PropertyChanged += (sender, args) =>
		{
			if (args.PropertyName is not nameof(AvaloniaQuestViewModel.HeaderMinSize)) return;

			Configuration.Config.FormQuest.HeaderMinSize = AvaloniaQuestViewModel.HeaderMinSize;
		};

		AvaloniaQuestViewModel.PropertyChanged += (sender, args) =>
		{
			if (args.PropertyName is not nameof(AvaloniaQuestViewModel.RowMinSize)) return;

			Configuration.Config.FormQuest.RowMinSize = AvaloniaQuestViewModel.RowMinSize;
		};
	}

	private void SubscribeToApis()
	{
		APIObserver o = APIObserver.Instance;

		o.ApiPort_Port.ResponseReceived += FleetChanged;
		o.ApiGetMember_Ship2.ResponseReceived += FleetChanged;
		o.ApiReqKousyou_DestroyShip.RequestReceived += FleetChanged;
		o.ApiReqKaisou_Remodeling.RequestReceived += FleetChanged;
		o.ApiReqHensei_Change.RequestReceived += FleetChanged;
		o.ApiReqHensei_PresetSelect.ResponseReceived += FleetChanged;
		o.ApiReqKaisou_Marriage.ResponseReceived += FleetChanged;

		o.ApiGetMember_Ship3.ResponseReceived += FleetChanged;
		o.ApiReqKaisou_SlotExchangeIndex.ResponseReceived += FleetChanged;
		o.ApiReqKaisou_SlotDeprive.ResponseReceived += FleetChanged;
	}

	private void FleetChanged(string apiname, dynamic data) => Updated();

	private void VisibleQuestsChanged(object? sender, PropertyChangedEventArgs e)
	{
		bool visibleQuestsChanged = e.PropertyName is
			nameof(AvaloniaQuestViewModel.QuestFilter.ShowRunningOnly) or
			nameof(AvaloniaQuestViewModel.QuestFilter.ShowOnce) or
			nameof(AvaloniaQuestViewModel.QuestFilter.ShowDaily) or
			nameof(AvaloniaQuestViewModel.QuestFilter.ShowWeekly) or
			nameof(AvaloniaQuestViewModel.QuestFilter.ShowMonthly) or
			nameof(AvaloniaQuestViewModel.QuestFilter.ShowOther);

		if (!visibleQuestsChanged) return;

		Configuration.Config.FormQuest.ShowRunningOnly = AvaloniaQuestViewModel.QuestFilter.ShowRunningOnly;
		Configuration.Config.FormQuest.ShowOnce = AvaloniaQuestViewModel.QuestFilter.ShowOnce;
		Configuration.Config.FormQuest.ShowDaily = AvaloniaQuestViewModel.QuestFilter.ShowDaily;
		Configuration.Config.FormQuest.ShowWeekly = AvaloniaQuestViewModel.QuestFilter.ShowWeekly;
		Configuration.Config.FormQuest.ShowMonthly = AvaloniaQuestViewModel.QuestFilter.ShowMonthly;
		Configuration.Config.FormQuest.ShowOther = AvaloniaQuestViewModel.QuestFilter.ShowOther;
	}

	private void ConfigurationChanged()
	{
		Configuration.ConfigurationData c = Configuration.Config;

		Title = GeneralRes.Quest;

		AvaloniaQuestViewModel.HeaderMinSize = c.FormQuest.HeaderMinSize;
		AvaloniaQuestViewModel.RowMinSize = c.FormQuest.RowMinSize;

		AvaloniaQuestViewModel.ShowFilter = c.FormQuest.ShowFilter;
		AvaloniaQuestViewModel.QuestFilter.ShowRunningOnly = c.FormQuest.ShowRunningOnly;
		AvaloniaQuestViewModel.QuestFilter.ShowOnce = c.FormQuest.ShowOnce;
		AvaloniaQuestViewModel.QuestFilter.ShowDaily = c.FormQuest.ShowDaily;
		AvaloniaQuestViewModel.QuestFilter.ShowWeekly = c.FormQuest.ShowWeekly;
		AvaloniaQuestViewModel.QuestFilter.ShowMonthly = c.FormQuest.ShowMonthly;
		AvaloniaQuestViewModel.QuestFilter.ShowOther = c.FormQuest.ShowOther;

		AvaloniaQuestViewModel.ShowQuestCode = c.FormQuest.ShowQuestCode;

		List<int> displayIndexes = c.FormQuest.DisplayIndexes;
		List<bool> visibilities = c.FormQuest.ColumnFilter?.List ?? [];
		List<int> widths = c.FormQuest.ColumnWidth?.List ?? [];

		int maxCount = Math.Max(visibilities.Count, Math.Max(widths.Count, displayIndexes.Count));

		AvaloniaQuestViewModel.DataGridViewModel.ColumnProperties.Clear();

		for (int i = 0; i < maxCount; i++)
		{
			int displayIndex = displayIndexes.Skip(i).FirstOrDefault(i);
			bool visible = visibilities.Skip(i).FirstOrDefault(true);
			int width = widths.Skip(i).FirstOrDefault();

			AvaloniaQuestViewModel.DataGridViewModel.ColumnProperties.Add(new()
			{
				Width = new(width),
				DisplayIndex = displayIndex,
				IsVisible = visible,
				Name = string.Empty,
			});
		}

		AvaloniaQuestViewModel.DataGridViewModel.SortDescriptions.Clear();

		foreach (SortDescriptionModel? sort in c.FormQuest.SortDescriptions.Select(ToAvaloniaSort))
		{
			AvaloniaQuestViewModel.DataGridViewModel.SortDescriptions.Add(sort);
		}

		AvaloniaQuestViewModel.QuestColorProvider.QuestCategoryForeground = Configuration.Config.UI.Quest_TypeFG;
		AvaloniaQuestViewModel.QuestColorProvider.FormationQuestBackground = Configuration.Config.UI.Quest_Type1Color;
		AvaloniaQuestViewModel.QuestColorProvider.SortieQuestBackground = Configuration.Config.UI.Quest_Type2Color;
		AvaloniaQuestViewModel.QuestColorProvider.PracticeQuestBackground = Configuration.Config.UI.Quest_Type3Color;
		AvaloniaQuestViewModel.QuestColorProvider.ExpeditionQuestBackground = Configuration.Config.UI.Quest_Type4Color;
		AvaloniaQuestViewModel.QuestColorProvider.SupplyQuestBackground = Configuration.Config.UI.Quest_Type5Color;
		AvaloniaQuestViewModel.QuestColorProvider.ConstructionQuestBackground = Configuration.Config.UI.Quest_Type6Color;
		AvaloniaQuestViewModel.QuestColorProvider.ModernizationQuestBackground = Configuration.Config.UI.Quest_Type7Color;

		AvaloniaQuestViewModel.QuestColorProvider.QuestProgressUnder50 = Configuration.Config.UI.Quest_ColorProcessLT50;
		AvaloniaQuestViewModel.QuestColorProvider.QuestProgressUnder80 = Configuration.Config.UI.Quest_ColorProcessLT80;
		AvaloniaQuestViewModel.QuestColorProvider.QuestProgressUnder100 = Configuration.Config.UI.Quest_ColorProcessLT100;
		AvaloniaQuestViewModel.QuestColorProvider.QuestProgressDefault = Configuration.Config.UI.Quest_ColorProcessDefault;

		AvaloniaQuestViewModel.QuestColorProvider.Background = Configuration.Config.UI.BackColor;
		AvaloniaQuestViewModel.QuestColorProvider.SubBackground = Configuration.Config.UI.SubBackColor;

		Updated();
	}

	private void SystemEvents_SystemShuttingDown()
	{
		try
		{
			Configuration.Config.FormQuest.ShowFilter = AvaloniaQuestViewModel.ShowFilter;
			Configuration.Config.FormQuest.ColumnFilter = AvaloniaQuestViewModel.DataGridViewModel.ColumnProperties.Select(c => c.IsVisible).ToList();
			Configuration.Config.FormQuest.ColumnWidth = AvaloniaQuestViewModel.DataGridViewModel.ColumnProperties.Select(c => (int)c.Width.DisplayValue).ToList();
			Configuration.Config.FormQuest.SortDescriptions = [.. AvaloniaQuestViewModel.DataGridViewModel.Items.SortDescriptions.OfType<DataGridSortDescription>().Select(ToWpfSort)];
			Configuration.Config.FormQuest.DisplayIndexes = [.. AvaloniaQuestViewModel.DataGridViewModel.ColumnProperties.Select(c => c.DisplayIndex)];
		}
		catch (Exception)
		{
			// *ぷちっ*
		}
	}

	private static SortDescriptionModel ToAvaloniaSort(SortDescription sortDescription) => new()
	{
		PropertyPath = sortDescription.PropertyName,
		Direction = sortDescription.Direction,
	};

	private static SortDescription ToWpfSort(DataGridSortDescription sortDescription) => new()
	{
		PropertyName = sortDescription.PropertyPath,
		Direction = sortDescription.Direction,
	};

	private void Updated()
	{
		if (!KCDatabase.Instance.Quest.IsLoaded) return;

		AvaloniaQuestViewModel.Updated();
	}

	[RelayCommand]
	private void MenuMain_Initialize_Click()
	{
		if (MessageBox.Show(QuestResources.Instance.InitializeQuestData, QuestResources.Instance.InitializeQuestTitle,
				MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) !=
			DialogResult.Yes)
		{
			return;
		}

		KCDatabase.Instance.Quest.Clear();
		KCDatabase.Instance.QuestProgress.Clear();
		ClearQuestView();
	}


	private void ClearQuestView()
	{
		AvaloniaQuestViewModel.Quests.Clear();
	}

	[RelayCommand]
	private void ManuMain_QuestTranslate_Click()
	{
		bool needTranslation = false;
		dynamic json = new JsonObject();
		foreach (QuestData quest in KCDatabase.Instance.Quest.Quests.Values)
		{
			if (quest.IsTranslated) continue;

			json[quest.ID.ToString()] = new
			{
				code = "",
				name_jp = quest.NameJP,
				name = "",
				desc_jp = quest.DescriptionJP.Replace("\r\n", "<br>"),
				desc = ""
			};
			needTranslation = true;
		}
		string serializedOutput = json.ToString();

		if (needTranslation == false)
		{
			MessageBox.Show(QuestResources.Instance.AllQuestsAreTranslated, QuestResources.Instance.Information, MessageBoxButtons.OK,
				MessageBoxIcon.Information);
			return;
		}

		ClipboardService.SetTextAndLogErrors(serializedOutput);
	}

	[RelayCommand]
	private void MenuProgress_Increment_Click()
	{
		if (AvaloniaQuestViewModel.SelectedQuest is null) return;

		int id = AvaloniaQuestViewModel.SelectedQuest.QuestId;

		var quest = KCDatabase.Instance.Quest[id];
		var progress = KCDatabase.Instance.QuestProgress[id];

		if (id == -1 || quest == null || progress == null) return;

		try
		{
			progress.Increment();
			Updated();

		}
		catch (Exception)
		{
			Logger.Add(3, string.Format(QuestResources.Instance.FailedToChangeQuestProgress, quest.Name));
			System.Media.SystemSounds.Hand.Play();
		}
	}

	[RelayCommand]
	private void MenuProgress_Decrement_Click()
	{
		if (AvaloniaQuestViewModel.SelectedQuest is null) return;

		int id = AvaloniaQuestViewModel.SelectedQuest.QuestId;

		var quest = KCDatabase.Instance.Quest[id];
		var progress = KCDatabase.Instance.QuestProgress[id];

		if (id == -1 || quest == null || progress == null) return;

		try
		{
			progress.Decrement();
			Updated();

		}
		catch (Exception)
		{
			Logger.Add(3, string.Format(QuestResources.Instance.FailedToChangeQuestProgress, quest.Name));
			System.Media.SystemSounds.Hand.Play();
		}
	}

	[RelayCommand]
	private void MenuProgress_Reset_Click()
	{
		if (AvaloniaQuestViewModel.SelectedQuest is null) return;

		int id = AvaloniaQuestViewModel.SelectedQuest.QuestId;

		QuestData? quest = KCDatabase.Instance.Quest[id];
		ProgressData? progress = KCDatabase.Instance.QuestProgress[id];

		if (id == -1 || (quest == null && progress == null)) return;

		if (MessageBox.Show(
				string.Format(QuestResources.Instance.QuestResetConfirmationText, (quest != null ? ($"『{quest.Name}』") : ($"ID: {id} "))),
				QuestResources.Instance.QuestResetConfirmationCaption,
				MessageBoxButtons.YesNo,
				MessageBoxIcon.Exclamation,
				MessageBoxDefaultButton.Button1) is not DialogResult.Yes)
		{
			return;
		}

		if (quest != null)
		{
			KCDatabase.Instance.Quest.Quests.Remove(quest);
		}

		if (progress != null)
		{
			KCDatabase.Instance.QuestProgress.Progresses.Remove(progress);
		}

		Updated();
	}

	[RelayCommand]
	private void ManageTracker()
	{
		if (AvaloniaQuestViewModel.SelectedQuest is null) return;

		QuestTrackerManager2ViewModel viewModel = Ioc.Default.GetRequiredService<QuestTrackerManager2ViewModel>();
		(TrackerModelV2 Model, IEnumerable<int> Progress)? bundledTracker =
			KCDatabase.Instance.SystemQuestTrackerManager.TryCopyTracker(AvaloniaQuestViewModel.SelectedQuest.QuestId);

		viewModel.ManageTracker(AvaloniaQuestViewModel.SelectedQuest.QuestId, bundledTracker?.Model, bundledTracker?.Progress);

		new QuestTrackerManager2Window(viewModel).Show(App.Current!.MainWindow!);
	}

	[RelayCommand]
	private void OpenColumnSelector()
	{
		List<ColumnViewModel> columns = AvaloniaQuestViewModel.DataGridViewModel.ColumnProperties
			.Select(column => new ColumnViewModel(column))
			.ToList();

		ColumnSelectorView columnSelectionView = new(new() { Columns = columns });

		if (columnSelectionView.ShowDialog() is true)
		{
			foreach (ColumnViewModel column in columns)
			{
				column.SaveChanges();
			}

			AvaloniaQuestViewModel.DataGridViewModel.RaiseColumnPropertiesChanged();
		}
	}
}
