using Avalonia.Data.Converters;

namespace ElectronicObserver.Avalonia.Views.Quest;

public static class Converters
{
	private static string GetQuestLabelType(int id) => id switch
	{
		1 => QuestResources.Instance.QuestOneTime,
		2 => QuestResources.Instance.Daily,
		3 => QuestResources.Instance.Weekly,
		6 => QuestResources.Instance.Monthly,
		7 => QuestResources.Instance.QuestOther,
		
		101 => QuestResources.Instance.QuestYearly + "1",
		102 => QuestResources.Instance.QuestYearly + "2",
		103 => QuestResources.Instance.QuestYearly + "3",
		104 => QuestResources.Instance.QuestYearly + "4",
		105 => QuestResources.Instance.QuestYearly + "5",
		106 => QuestResources.Instance.QuestYearly + "6",
		107 => QuestResources.Instance.QuestYearly + "7",
		108 => QuestResources.Instance.QuestYearly + "8",
		109 => QuestResources.Instance.QuestYearly + "9",
		110 => QuestResources.Instance.QuestYearly + "10",
		111 => QuestResources.Instance.QuestYearly + "11",
		112 => QuestResources.Instance.QuestYearly + "12",
		
		_ => id.ToString(),
	};

	public static FuncValueConverter<int, string> QuestLabelDisplayConverter { get; } = new(GetQuestLabelType);
	
	private static string GetQuestCategory(QuestCategory id) => id switch
	{
		QuestCategory.Formation => QuestResources.Instance.Formation,
		
		QuestCategory.Sortie or
		QuestCategory.Sortie2 or
		QuestCategory.Sortie3 or
		QuestCategory.Other => QuestResources.Instance.Sortie,
		
		QuestCategory.Practice=> QuestResources.Instance.Practice,
		QuestCategory.Expedition => QuestResources.Instance.Expedition,
		QuestCategory.Supply => QuestResources.Instance.Supply,
		
		QuestCategory.Construction or
		QuestCategory.Construction2 => QuestResources.Instance.Construction,
		
		QuestCategory.Modernization => QuestResources.Instance.Modernization,
		
		_ => QuestResources.Instance.Unknown,
	};
	
	public static FuncValueConverter<QuestCategory, string> QuestCategoryDisplayConverter { get; } = new(GetQuestCategory);
}
