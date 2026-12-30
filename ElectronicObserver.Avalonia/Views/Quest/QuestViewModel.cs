using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ElectronicObserver.Avalonia.QuestTrackerManager2;
using ElectronicObserver.Core;
using ElectronicObserver.Core.Services;
using ElectronicObserver.Core.Types.Quests;

namespace ElectronicObserver.Avalonia.Views.Quest;

public sealed partial class QuestViewModel : ObservableObject
{
	private IClipboardService ClipboardService { get; }
	private IQuestProvider QuestProvider { get; }
	public QuestColorProvider QuestColorProvider { get; } = new();

	public QuestFilterViewModel QuestFilter { get; } = new();
	public ObservableCollection<QuestItemViewModel> Quests { get; } = [];
	public Controls.DataGrid.DataGridViewModel<QuestItemViewModel> DataGridViewModel { get; }

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(SearchEnabled))]
	public partial QuestItemViewModel? SelectedQuest { get; set; }

	public bool SearchEnabled => SelectedQuest is not null;

	private string SearchKey => SelectedQuest switch
	{
		{ QuestName: { Length: > 25 } name } => $"{name[..22]}...",
		{ QuestName: { } name } => name,
		_ => "",
	};

	public string DuckDuckGoSearchText => SelectedQuest switch
	{
		{ } => string.Format(QuestResources.Instance.LookUpSpecificQuestOnDuckDuckGo, SearchKey),
		_ => QuestResources.Instance.LookUpQuestOnDuckDuckGo,
	};

	public string StartpageSearchText => SelectedQuest switch
	{
		{ } => string.Format(QuestResources.Instance.LookUpSpecificQuestOnStartpage, SearchKey),
		_ => QuestResources.Instance.LookUpQuestOnStartpage,
	};

	public string WikiSearchText => SelectedQuest switch
	{
		{ } => string.Format(QuestResources.Instance.LookUpSpecificQuestOnWiki, SearchKey),
		_ => QuestResources.Instance.MenuMain_KcwikiQuest,
	};

	[ObservableProperty] public partial bool ShowFilter { get; set; }
	[ObservableProperty] public partial int HeaderMinSize { get; set; }
	[ObservableProperty] public partial int RowMinSize { get; set; }
	[ObservableProperty] public partial bool ShowQuestCode { get; set; }
	
	public required ICommand CopyUntranslatedQuestsCommand { get; init; }
	public required ICommand IncrementCommand { get; init; }
	public required ICommand DecrementCommand { get; init; }
	public required ICommand InitializeCommand { get; init; }
	public required ICommand ManageTrackerCommand { get; init; }
	public required ICommand OpenColumnSelectorCommand { get; init; }
	public required Action<Exception, string> SendErrorReport { get; init; }

	public QuestViewModel(IClipboardService clipboardService, IQuestProvider questProvider)
	{
		ClipboardService = clipboardService;
		QuestProvider = questProvider;

		DataGridViewModel = new(Quests, QuestFilter);

		Updated();
	}

	public void Updated()
	{
		// if (!KCDatabase.Instance.Quest.IsLoaded) return;

		Quests.Clear();

		var indexedQuests = QuestProvider.GetAllQuests()
			.OrderBy(q => q.QuestID)
			.Select((q, i) => (q, i));

		foreach ((IQuestData q, int questIndex) in indexedQuests)
		{
			QuestItemViewModel row = new(q)
			{
				QuestPage = questIndex / 5,
				State = q.State switch
				{
					3 => null,
					_ => q.State == 2,
				},
				StateToolTip = $"{QuestResources.Instance.Page} #{questIndex / 5 + 1}",
				Category = (QuestCategory)q.Category,
			};

			QuestDetails details = QuestProvider.GetQuestDetails(q.QuestID);

			SetNameTooltip(row, q, details, ShowQuestCode);
			SetProgress(row, q, details);
			SetCondition(row, details);

			Quests.Add(row);
		}
	}

	private static void SetNameTooltip(QuestItemViewModel row, IQuestData q, QuestDetails details, bool showQuestCode)
	{
		StringBuilder toolTip = new();
		StringBuilder toolTipExtra = new();
		
		string name = showQuestCode switch
		{
			true => $"{q.Code}: {q.Code}",
			_ => q.Name,
		};
		
		toolTip.AppendLine($"{name} (ID: {q.QuestID})");
		toolTip.Append($"{q.Description}");

		if (!string.IsNullOrEmpty(details.ClearCondition))
		{
			toolTip.AppendLine();
			toolTip.Append($"{details.ClearCondition}");
		}

		if (!string.IsNullOrEmpty(details.ConditionDisplay))
		{
			toolTip.AppendLine();
			toolTip.AppendLine();
			toolTip.Append($"{details.ConditionDisplay}");
		}

		if (q.Type != 1 && q.GetProgressResetType() is QuestResetType.Daily)
		{
			toolTipExtra.AppendLine();
			toolTipExtra.Append(QuestResources.Instance.ProgressResetsDaily);
		}

		if (details.EndTime is DateTime endTime)
		{
			toolTipExtra.AppendLine();
			toolTipExtra.AppendFormat(QuestResources.Instance.QuestEndsOn, endTime);
		}

		if (row.NameToolTipExtra?.Length > 0)
		{
			toolTip.AppendLine();
		}
		
		row.NameToolTip = toolTip.ToString();
		row.NameToolTipExtra = toolTipExtra.ToString();
	}

	private static void SetProgress(QuestItemViewModel row, IQuestData q, QuestDetails details)
	{
		string progressDisplay;
		double progressPercentage;

		if (q.State == 3)
		{
			progressDisplay = QuestResources.Instance.Complete;
			progressPercentage = 1.0;
		}
		else
		{
			if (details.ProgressDisplay is not null && details.ProgressPercentage is double p)
			{
				progressDisplay = details.ProgressDisplay;
				progressPercentage = p;
			}
			else
			{
				switch (q.Progress)
				{
					case 0:
						progressDisplay = "-";
						progressPercentage = 0.0;
						break;
					case 1:
						progressDisplay = QuestResources.Instance.Over50;
						progressPercentage = 0.5;
						break;
					case 2:
						progressDisplay = QuestResources.Instance.Over80;
						progressPercentage = 0.8;
						break;
					default:
						progressDisplay = "???";
						progressPercentage = 0.0;
						break;
				}
			}
		}

		row.Progress = progressPercentage;
		row.ProgressToolTip = progressDisplay;
		row.ProgressText = progressDisplay
			.Replace("\r\n", " ")
			.Replace("\n\r", " ")
			.Replace("\n", " ")
			.Replace("\r", " ");
	}

	private static void SetCondition(QuestItemViewModel row, QuestDetails details)
	{
		if (details.ConditionDetails is { Count: > 0 } fleetResults)
		{
			row.MatchesCondition = fleetResults switch
			{
				[] => null,
				[{ Matches: true, HasUnknownCondition: false or null }, ..] => true,
				_ when fleetResults.Any(r => r.HasUnknownCondition is true) => null,
				_ when fleetResults.All(r => !r.Matches) => false,
				_ => null,
			};

			row.MatchesConditionToolTip = fleetResults.Any(r => r.HasUnknownCondition is true) switch
			{
				true => QuestTrackerManagerResources.Instance.UnknownCondition,
				_ => string.Join("\r\n", fleetResults.Select(r => string.Format(
					r.Matches switch
					{
						true => QuestResources.Instance.FleetMatchesCondition,
						_ => QuestResources.Instance.FleetDoesNotMatchCondition,
					},
					$"#{r.Fleet.FleetID} {r.Fleet.Name}"))),
			};
		}
		else
		{
			row.MatchesCondition = null;
			row.MatchesConditionToolTip = QuestResources.Instance.FleetConditionNotConfigured;
		}
	}

	[RelayCommand]
	private void ToggleFilter() => ShowFilter = !ShowFilter;

	[RelayCommand]
	private void CopyQuestName()
	{
		if (SelectedQuest is null) return;
		
		ClipboardService.SetTextAndLogErrors(SelectedQuest.QuestName);
	}

	[RelayCommand]
	private void CopyQuestDescription()
	{
		if (SelectedQuest is null) return;
		
		ClipboardService.SetTextAndLogErrors(SelectedQuest.QuestDescription.Replace(Environment.NewLine, string.Empty));
	}
	
	[RelayCommand]
	private void LookUpOnDuckDuckGo()
	{
		if (SelectedQuest is null) return;

		string url =
			@"https://www.duckduckgo.com/?q=" +
			Uri.EscapeDataString(SelectedQuest.QuestCode) +
			"+" +
			Uri.EscapeDataString(SelectedQuest.QuestName) +
			QuestResources.Instance.SearchEngineKancolleSpecifier;

		SearchOnline(url);
	}
	
	[RelayCommand]
	private void LookUpOnStartpage()
	{
		if (SelectedQuest is null) return;

		string url =
			@"https://www.startpage.com/do/metasearch.pl?query=" +
			Uri.EscapeDataString(SelectedQuest.QuestCode) +
			"+" +
			Uri.EscapeDataString(SelectedQuest.QuestName) +
			QuestResources.Instance.SearchEngineKancolleSpecifier;

		SearchOnline(url);
	}
	
	[RelayCommand]
	private void LookUpOnWiki()
	{
		if (SelectedQuest == null) return;

		string url = SelectedQuest.QuestCode switch
		{
			"" => @"https://www.duckduckgo.com/?q=" + Uri.EscapeDataString(SelectedQuest.QuestName) + "+" + Uri.EscapeDataString(QuestResources.Instance.SearchOnWikiQuery),
			_ => string.Format(QuestResources.Instance.SearchLinkWiki, Uri.EscapeDataString(SelectedQuest.QuestCode)),
		};

		SearchOnline(url);
	}

	private void SearchOnline(string url)
	{
		try
		{
			ProcessStartInfo psi = new()
			{
				FileName = url,
				UseShellExecute = true,
			};
			Process.Start(psi);
		}
		catch (Exception ex)
		{
			SendErrorReport(ex, QuestResources.Instance.FailedToOpenKancolleWiki);
		}
	}
}
