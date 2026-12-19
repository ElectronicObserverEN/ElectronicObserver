using ElectronicObserver.Avalonia.QuestTrackerManager2;

namespace ElectronicObserver.ViewModels.Translations;

public class QuestTrackerManagerTranslationViewModel : TranslationBaseViewModel
{
	public string Flagship => QuestTrackerManagerResources.Instance.Flagship;
	public string Copy => QuestTrackerManagerResources.Instance.Copy;
	public string ShowDetails => QuestTrackerManagerResources.Instance.ShowDetails;
	public string MustBeFlagship => QuestTrackerManagerResources.Instance.MustBeFlagship;
	public string File => QuestTrackerManagerResources.Instance.File;
	public string Load => QuestTrackerManagerResources.Instance.Load;
	public string CopyTrackersToClipboard => QuestTrackerManagerResources.Instance.CopyTrackersToClipboard;
	public string Warning => QuestTrackerManagerResources.Instance.Warning;
	public string TrackerOverwrite => QuestTrackerManagerResources.Instance.TrackerOverwrite;

	public string UnknownTask => QuestTrackerManagerResources.Instance.UnknownTask;
	public string UnknownCondition => QuestTrackerManagerResources.Instance.UnknownCondition;

	public string Title => QuestTrackerManagerResources.Instance.Title;
}
