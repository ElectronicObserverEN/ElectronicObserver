using System;
using System.Collections.Generic;
using System.Linq;
using ElectronicObserver.Avalonia.ResourceChart;
using ElectronicObserver.Data;
using ElectronicObserver.Resource.Record;

namespace ElectronicObserver.Window.Dialog.ResourceChart;

public static class ResourceChartWindowFactory
{
	public static ResourceChartWPF Create()
	{
		IEnumerable<ResourceChartRecord> records = RecordManager.Instance.Resource.Record
			.Select(record => new ResourceChartRecord
			{
				Date = record.Date,
				Fuel = record.Fuel,
				Ammo = record.Ammo,
				Steel = record.Steel,
				Bauxite = record.Bauxite,
				InstantConstruction = record.InstantConstruction,
				InstantRepair = record.InstantRepair,
				DevelopmentMaterial = record.DevelopmentMaterial,
				ModdingMaterial = record.ModdingMaterial,
				HqExp = record.HQExp,
			});

		MaterialData material = KCDatabase.Instance.Material;
		AdmiralData admiral = KCDatabase.Instance.Admiral;

		if (material.IsAvailable && admiral.IsAvailable)
		{
			records = records.Append(new()
			{
				Date = DateTime.Now,
				Fuel = material.Fuel,
				Ammo = material.Ammo,
				Steel = material.Steel,
				Bauxite = material.Bauxite,
				InstantConstruction = material.InstantConstruction,
				InstantRepair = material.InstantRepair,
				DevelopmentMaterial = material.DevelopmentMaterial,
				ModdingMaterial = material.ModdingMaterial,
				HqExp = admiral.Exp
			});
		}

		ResourceChartViewModel viewModel = new(records);

		return new ResourceChartWPF(viewModel);
	}
}
