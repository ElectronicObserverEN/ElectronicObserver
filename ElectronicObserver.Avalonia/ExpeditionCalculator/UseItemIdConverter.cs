using System.Globalization;
using Avalonia.Data.Converters;
using ElectronicObserver.Core.Types;

namespace ElectronicObserver.Avalonia.ExpeditionCalculator;

public class UseItemIdConverter : IValueConverter
{
	public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		return value switch
		{
			UseItemId.Fuel => ExpeditionCalculatorResources.Instance.Fuel,
			UseItemId.Ammo => ExpeditionCalculatorResources.Instance.Ammo,
			UseItemId.Steel => ExpeditionCalculatorResources.Instance.Steel,
			UseItemId.Bauxite => ExpeditionCalculatorResources.Instance.Bauxite,
			UseItemId.InstantRepair => ExpeditionCalculatorResources.Instance.InstantRepair,
			UseItemId.InstantConstruction => ExpeditionCalculatorResources.Instance.InstantConstruction,
			UseItemId.DevelopmentMaterial => ExpeditionCalculatorResources.Instance.DevelopmentMaterial,
			UseItemId.ImproveMaterial => ExpeditionCalculatorResources.Instance.ImproveMaterial,
			UseItemId.FurnitureBoxSmall => ExpeditionCalculatorResources.Instance.FurnitureBoxSmall,
			UseItemId.FurnitureBoxMedium => ExpeditionCalculatorResources.Instance.FurnitureBoxMedium,
			UseItemId.FurnitureBoxLarge => ExpeditionCalculatorResources.Instance.FurnitureBoxLarge,
			UseItemId.MoraleFoodIrako => ExpeditionCalculatorResources.Instance.MoraleFoodIrako,
			_ => "???",
		};
	}

	public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
