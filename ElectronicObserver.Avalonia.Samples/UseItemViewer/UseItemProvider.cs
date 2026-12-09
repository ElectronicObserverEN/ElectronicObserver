using System.Collections.Generic;
using ElectronicObserver.Avalonia.UseItemViewer;
using ElectronicObserver.Core.Types;

namespace ElectronicObserver.Avalonia.Samples.UseItemViewer;

public sealed class UseItemProvider : IUseItemProvider
{
	/// <inheritdoc />
	public List<UseItem> UseItems { get; } =
	[
		new() { Id = UseItemId.FurnitureBoxSmall, Count = 45 },
		new() { Id = UseItemId.FurnitureBoxMedium, Count = 2 },
		new() { Id = UseItemId.FurnitureBoxLarge, Count = 2 },
		new() { Id = UseItemId.FurnitureFairy, Count = 12 },
		new() { Id = UseItemId.MoraleFoodMamiya, Count = 416 },
		new() { Id = UseItemId.ValentineChocolate, Count = 15 },
		new() { Id = UseItemId.Medals, Count = 827 },
		new() { Id = UseItemId.MoraleFoodIrako, Count = 949 },
		new() { Id = UseItemId.PresentBox, Count = 239 },
		new() { Id = UseItemId.FirstClassMedal, Count = 33 },
		new() { Id = UseItemId.ReinforcementExpansion, Count = 45 },
		new() { Id = UseItemId.PrototypeFlightDeckCatapult, Count = 17 },
		new() { Id = UseItemId.Saury, Count = 22 },
		new() { Id = UseItemId.SkilledCrewMember, Count = 59 },
		new() { Id = UseItemId.NeTypeEngine, Count = 15 },
		new() { Id = UseItemId.ConstructionBattalion, Count = 9 },
		new() { Id = UseItemId.NewModelAircraftBlueprint, Count = 10 },
		new() { Id = UseItemId.NewModelArtilleryArmamentMaterials, Count = 137 },
		new() { Id = UseItemId.NewModelAviationArmamentMaterials, Count = 91 },
		new() { Id = UseItemId.ActionReport, Count = 59 },
		new() { Id = UseItemId.StraitMedal, Count = 1 },
		new() { Id = UseItemId.ShoGoMedalKou, Count = 1 },
		new() { Id = UseItemId.EmergencyRepairMaterial, Count = 112 },
		new() { Id = UseItemId.NewModelRocketDevelopmentMaterials, Count = 27 },
		new() { Id = UseItemId.NewModelArmamentMaterials, Count = 93 },
		new() { Id = UseItemId.SubmarineSupplyMaterials, Count = 56 },
		new() { Id = UseItemId.SeaColoredRibbon, Count = 8 },
		new() { Id = UseItemId.WhiteSash, Count = 5 },
		new() { Id = UseItemId.LatestOverseasWarshipTechnology, Count = 55 },
		new() { Id = UseItemId.NightSkilledCrewMember, Count = 2 },
		new() { Id = UseItemId.SpecialAviationRation, Count = 18 },
		new() { Id = UseItemId.ArsenalResources, Count = 17 },
		new() { Id = UseItemId.HangarExpansion, Count = 27 },
		new() { Id = UseItemId.ImproveMaterial, Count = 481 },
		new() { Id = UseItemId.InstantRepair, Count = 2424 },
		new() { Id = UseItemId.InstantConstruction, Count = 490 },
		new() { Id = UseItemId.DevelopmentMaterial, Count = 1608 },
		new() { Id = UseItemId.RepairTeam, Count = 10 },
		new() { Id = UseItemId.RepairGoddess, Count = 41 },
		new() { Id = UseItemId.CannedSaury, Count = 8 },
		new() { Id = UseItemId.CombatRation, Count = 53 },
		new() { Id = UseItemId.UnderwayReplenishment, Count = 153 },
		new() { Id = UseItemId.CombatRationSpecialOnigiri, Count = 3 },
	];
}
