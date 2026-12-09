using CommunityToolkit.Mvvm.ComponentModel;
using ElectronicObserver.Core.Types;

namespace ElectronicObserver.Avalonia.UseItemViewer;

public sealed class UseItemViewerViewModel : ObservableObject
{
	private IUseItemProvider Provider { get; }

	private static List<UseItemId?> StandardInventoryOrder { get; } =
	[
		UseItemId.MarriageRingAndPapers,
		UseItemId.Medals,
		UseItemId.ImproveMaterial,
		UseItemId.MoraleFoodIrako,
		UseItemId.PresentBox,
		UseItemId.ValentineChocolate,
		UseItemId.FirstClassMedal,
		UseItemId.NewModelAircraftBlueprint,

		UseItemId.FurnitureBoxSmall,
		UseItemId.FurnitureBoxMedium,
		UseItemId.FurnitureBoxLarge,
		UseItemId.MoraleFoodMamiya,
		UseItemId.RemodelBlueprints,
		UseItemId.FurnitureFairy,
		UseItemId.HeadquartersPersonnel,
		UseItemId.ReinforcementExpansion,

		UseItemId.InstantRepair,
		UseItemId.InstantConstruction,
		UseItemId.DevelopmentMaterial,
		UseItemId.DockKey,
		UseItemId.RepairTeam,
		UseItemId.RepairGoddess,
		UseItemId.Hishimochi,
		UseItemId.Saury, // multi use

		UseItemId.SkilledCrewMember,
		UseItemId.PrototypeFlightDeckCatapult,
		UseItemId.NeTypeEngine,
		UseItemId.CannedSaury,
		UseItemId.CombatRation,
		UseItemId.UnderwayReplenishment,
		UseItemId.ConstructionBattalion,
		UseItemId.SubmarineSupplyMaterials,
	];

	private static List<UseItemId?> ExpandedInventoryOrder { get; } =
	[
		UseItemId.Pumpkin,
		null,
		UseItemId.ActionReport,
		UseItemId.NightSkilledCrewMember,
		UseItemId.ArsenalExpansionKey,

		UseItemId.NewModelArtilleryArmamentMaterials,
		UseItemId.NewModelAviationArmamentMaterials,
		UseItemId.NewModelRocketDevelopmentMaterials,
		UseItemId.LatestOverseasWarshipTechnology,
		UseItemId.ArsenalResources,

		UseItemId.CombatRationSpecialOnigiri,
		UseItemId.EmergencyRepairMaterial,
		UseItemId.NewModelArmamentMaterials,
		UseItemId.HangarExpansion,
		null,

		UseItemId.SeaColoredRibbon,
		UseItemId.WhiteSash,
		UseItemId.SetsubunBeans,
		UseItemId.SpecialAviationRation,
		null,
	];

	public List<UseItem?> StandardInventoryItems { get; }
	public List<UseItem?> ExpandedInventoryItems { get; }

	public UseItemViewerViewModel(IUseItemProvider provider)
	{
		Provider = provider;

		List<UseItem> items = Provider.UseItems;

		StandardInventoryItems = BuildItemList(StandardInventoryOrder, items);
		ExpandedInventoryItems = BuildItemList(ExpandedInventoryOrder, items);
	}

	private static List<UseItem?> BuildItemList(List<UseItemId?> order, List<UseItem> items) =>
		[.. order.Select(oId => items.FirstOrDefault(i => UseItemCompare(oId, i.Id)))];

	private static bool UseItemCompare(UseItemId? orderItemId, UseItemId itemId) => orderItemId switch
	{
		UseItemId.Saury => itemId is
			UseItemId.Saury or
			UseItemId.DecorationMaterial or
			UseItemId.TeruTeruBozu or
			UseItemId.XmasSelectGiftBox,

		_ => orderItemId == itemId,
	};
}
