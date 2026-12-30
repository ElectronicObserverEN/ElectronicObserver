using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using Color = System.Drawing.Color;

namespace ElectronicObserver.Avalonia.Views.Quest;

public sealed partial class QuestColorProvider : ObservableObject
{
	[ObservableProperty] public partial int Revision { get; set; }
	
	[ObservableProperty] public partial Color QuestCategoryForeground { get; set; }
	[ObservableProperty] public partial Color FormationQuestBackground { get; set; }
	[ObservableProperty] public partial Color SortieQuestBackground { get; set; }
	[ObservableProperty] public partial Color PracticeQuestBackground { get; set; }
	[ObservableProperty] public partial Color ExpeditionQuestBackground { get; set; }
	[ObservableProperty] public partial Color SupplyQuestBackground { get; set; }
	[ObservableProperty] public partial Color ConstructionQuestBackground { get; set; }
	[ObservableProperty] public partial Color ModernizationQuestBackground { get; set; }
	
	[ObservableProperty] public partial Color QuestProgressUnder50 { get; set; }
	[ObservableProperty] public partial Color QuestProgressUnder80 { get; set; }
	[ObservableProperty] public partial Color QuestProgressUnder100 { get; set; }
	[ObservableProperty] public partial Color QuestProgressDefault { get; set; }
	
	[ObservableProperty] public partial Color Background { get; set; }
	[ObservableProperty] public partial Color SubBackground { get; set; }

	[ObservableProperty] public partial SolidColorBrush? QuestCategoryForegroundBrush { get; private set; }
	public SolidColorBrush? FormationQuestBackgroundBrush { get; private set; }
	public SolidColorBrush? SortieQuestBackgroundBrush { get; private set; }
	public SolidColorBrush? PracticeQuestBackgroundBrush { get; private set; }
	public SolidColorBrush? ExpeditionQuestBackgroundBrush { get; private set; }
	public SolidColorBrush? SupplyQuestBackgroundBrush { get; private set; }
	public SolidColorBrush? ConstructionQuestBackgroundBrush { get; private set; }
	public SolidColorBrush? ModernizationQuestBackgroundBrush { get; private set; }
	
	public SolidColorBrush? QuestProgressUnder50Brush { get; private set; }
	public SolidColorBrush? QuestProgressUnder80Brush { get; private set; }
	public SolidColorBrush? QuestProgressUnder100Brush { get; private set; }
	public SolidColorBrush? QuestProgressDefaultBrush { get; private set; }
	
	public SolidColorBrush? BackgroundBrush { get; private set; }
	public SolidColorBrush? SubBackgroundBrush { get; private set; }

	partial void OnQuestCategoryForegroundChanged(Color value)
	{
		QuestCategoryForegroundBrush = ToBrush(value);
	}

	partial void OnFormationQuestBackgroundChanged(Color value)
	{
		FormationQuestBackgroundBrush = ToBrush(value);
		Revision++;
	}

	partial void OnSortieQuestBackgroundChanged(Color value)
	{
		SortieQuestBackgroundBrush = ToBrush(value);
		Revision++;
	}

	partial void OnPracticeQuestBackgroundChanged(Color value)
	{
		PracticeQuestBackgroundBrush = ToBrush(value);
		Revision++;
	}

	partial void OnExpeditionQuestBackgroundChanged(Color value)
	{
		ExpeditionQuestBackgroundBrush = ToBrush(value);
		Revision++;
	}

	partial void OnSupplyQuestBackgroundChanged(Color value)
	{
		SupplyQuestBackgroundBrush = ToBrush(value);
		Revision++;
	}

	partial void OnConstructionQuestBackgroundChanged(Color value)
	{
		ConstructionQuestBackgroundBrush = ToBrush(value);
		Revision++;
	}

	partial void OnModernizationQuestBackgroundChanged(Color value)
	{
		ModernizationQuestBackgroundBrush = ToBrush(value);
		Revision++;
	}

	partial void OnQuestProgressUnder50Changed(Color value)
	{
		QuestProgressUnder50Brush = ToBrush(value);
		Revision++;
	}

	partial void OnQuestProgressUnder80Changed(Color value)
	{
		QuestProgressUnder80Brush = ToBrush(value);
		Revision++;
	}

	partial void OnQuestProgressUnder100Changed(Color value)
	{
		QuestProgressUnder100Brush = ToBrush(value);
		Revision++;
	}

	partial void OnQuestProgressDefaultChanged(Color value)
	{
		QuestProgressDefaultBrush = ToBrush(value);
		Revision++;
	}

	partial void OnBackgroundChanged(Color value)
	{
		BackgroundBrush = ToBrush(value);
		Revision++;
	}

	partial void OnSubBackgroundChanged(Color value)
	{
		SubBackgroundBrush = ToBrush(value);
		Revision++;
	}

	private static SolidColorBrush ToBrush(Color color)
	{
		return new((uint)color.ToArgb());
	}
}
