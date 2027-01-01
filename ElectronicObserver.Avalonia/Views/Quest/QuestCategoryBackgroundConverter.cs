using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace ElectronicObserver.Avalonia.Views.Quest;

public class QuestCategoryBackgroundConverter : IMultiValueConverter
{
	public object Convert(
		IList<object?> values,
		Type targetType,
		object? parameter,
		CultureInfo culture)
	{
		if (values.FirstOrDefault() is not QuestCategory category) return Brushes.Transparent;
		if (values.Skip(1).FirstOrDefault() is not QuestColorProvider colorProvider) return Brushes.Transparent;

		IBrush? brush = category switch
		{
			QuestCategory.Formation => colorProvider.FormationQuestBackgroundBrush,

			QuestCategory.Sortie or
			QuestCategory.Sortie2 or
			QuestCategory.Sortie3 or
			QuestCategory.Other => colorProvider.SortieQuestBackgroundBrush,

			QuestCategory.Practice => colorProvider.PracticeQuestBackgroundBrush,
			QuestCategory.Expedition => colorProvider.ExpeditionQuestBackgroundBrush,
			QuestCategory.Supply => colorProvider.SupplyQuestBackgroundBrush,

			QuestCategory.Construction or
			QuestCategory.Construction2 => colorProvider.ConstructionQuestBackgroundBrush,

			QuestCategory.Modernization => colorProvider.ModernizationQuestBackgroundBrush,

			_ => null,
		};

		return brush ?? Brushes.Transparent;
	}
}
