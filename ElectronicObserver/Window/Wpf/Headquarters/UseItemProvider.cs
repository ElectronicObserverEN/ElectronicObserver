using System;
using System.Collections.Generic;
using System.Linq;
using ElectronicObserver.Avalonia.UseItemViewer;
using ElectronicObserver.Core.Types;
using ElectronicObserver.Data;

namespace ElectronicObserver.Window.Wpf.Headquarters;

public sealed class UseItemProvider : IUseItemProvider
{
	public List<Avalonia.UseItemViewer.UseItem> UseItems
	{
		get
		{
			List<Avalonia.UseItemViewer.UseItem> items = KCDatabase.Instance.UseItems.Values
				.Select(i => new Avalonia.UseItemViewer.UseItem { Id = (UseItemId)i.ItemID, Count = i.Count })
				.ToList();

			items.Add(new() { Id = UseItemId.ImproveMaterial, Count = KCDatabase.Instance.Material.ModdingMaterial });
			items.Add(new() { Id = UseItemId.InstantRepair, Count = KCDatabase.Instance.Material.InstantRepair });
			items.Add(new() { Id = UseItemId.InstantConstruction, Count = KCDatabase.Instance.Material.InstantConstruction });
			items.Add(new() { Id = UseItemId.DevelopmentMaterial, Count = KCDatabase.Instance.Material.DevelopmentMaterial });

			items.Add(new() { Id = UseItemId.RepairTeam, Count = OwnedEquipmentCount(EquipmentId.DamageControl_EmergencyRepairPersonnel) });
			items.Add(new() { Id = UseItemId.RepairGoddess, Count = OwnedEquipmentCount(EquipmentId.DamageControl_EmergencyRepairGoddess) });
			items.Add(new() { Id = UseItemId.CannedSaury, Count = OwnedEquipmentCount(EquipmentId.Ration_CannedSaury) });
			items.Add(new() { Id = UseItemId.CombatRation, Count = OwnedEquipmentCount(EquipmentId.Ration_CombatRation) });
			items.Add(new() { Id = UseItemId.UnderwayReplenishment, Count = OwnedEquipmentCount(EquipmentId.Supplies_UnderwayReplenishment) });
			items.Add(new() { Id = UseItemId.CombatRationSpecialOnigiri, Count = OwnedEquipmentCount(EquipmentId.Ration_CombatRation_SpecialOnigiri) });

			return items;
		}
	}

	public static int OwnedEquipmentCount(EquipmentId id) => KCDatabase.Instance.Equipments.Values
		.Count(e => e?.EquipmentId == id);
}
