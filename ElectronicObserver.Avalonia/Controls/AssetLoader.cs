using System.Collections.Concurrent;
using Avalonia.Media.Imaging;
using ElectronicObserver.Avalonia.UseItemViewer;
using ElectronicObserver.Core.Types;

namespace ElectronicObserver.Avalonia.Controls;

public static class AssetLoader
{
	private static ConcurrentDictionary<EquipmentIconType, Lazy<Task<Bitmap?>>> EquipmentAssetCache { get; } = [];
	private static ConcurrentDictionary<UseItemId, Lazy<Task<Bitmap?>>> UseItemAssetCache { get; } = [];
	private static ConcurrentDictionary<IListId, Lazy<Task<Bitmap?>>> IListAssetCache { get; } = [];

	public static async Task<Bitmap?> GetEquipmentAsset(EquipmentIconType iconType)
	{
		Lazy<Task<Bitmap?>> lazyIcon = EquipmentAssetCache.GetOrAdd(
			iconType,
			_ => new(() => GetBitmap(iconType)));
		
		return await lazyIcon.Value;
	}

	public static async Task<Bitmap?> GetUseItemAsset(UseItemId iconType)
	{
		Lazy<Task<Bitmap?>> lazyIcon = UseItemAssetCache.GetOrAdd(
			iconType,
			_ => new(() => GetBitmap(iconType)));
		
		return await lazyIcon.Value;
	}

	public static async Task<Bitmap?> GetIListAsset(IListId iconType)
	{
		Lazy<Task<Bitmap?>> lazyIcon = IListAssetCache.GetOrAdd(
			iconType,
			_ => new(() => GetBitmap(iconType)));
		
		return await lazyIcon.Value;
	}

	private static async Task<Bitmap?> GetBitmap(EquipmentIconType iconType)
	{
		const string basePath = "Assets/Equipment";

		string fileName = iconType switch
		{
			EquipmentIconType.Nothing => "Nothing.png",
			EquipmentIconType.MainGunSmall => "MainGunS.png",
			EquipmentIconType.MainGunMedium => "MainGunM.png",
			EquipmentIconType.MainGunLarge => "MainGunL.png",
			EquipmentIconType.SecondaryGun => "SecondaryGun.png",
			EquipmentIconType.Torpedo => "Torpedo.png",
			EquipmentIconType.CarrierBasedFighter => "CarrierBasedFighter.png",
			EquipmentIconType.CarrierBasedBomber => "CarrierBasedBomber.png",
			EquipmentIconType.CarrierBasedTorpedo => "CarrierBasedTorpedo.png",
			EquipmentIconType.CarrierBasedRecon => "CarrierBasedRecon.png",
			EquipmentIconType.Seaplane => "Seaplane.png",
			EquipmentIconType.Radar => "Radar.png",
			EquipmentIconType.AAShell => "AAShell.png",
			EquipmentIconType.APShell => "APShell.png",
			EquipmentIconType.DamageControl => "DamageControl.png",
			EquipmentIconType.AAGun => "AAGun.png",
			EquipmentIconType.HighAngleGun => "HighAngleGun.png",
			EquipmentIconType.DepthCharge => "DepthCharge.png",
			EquipmentIconType.Sonar => "Sonar.png",
			EquipmentIconType.Engine => "Engine.png",
			EquipmentIconType.LandingCraft => "LandingCraft.png",
			EquipmentIconType.Autogyro => "Autogyro.png",
			EquipmentIconType.ASPatrol => "ASPatrol.png",
			EquipmentIconType.ExtraArmor => "Bulge.png",
			EquipmentIconType.Searchlight => "Searchlight.png",
			EquipmentIconType.TransportContainer => "DrumCanister.png",
			EquipmentIconType.RepairFacility => "RepairFacility.png",
			EquipmentIconType.StarShell => "Flare.png",
			EquipmentIconType.CommandFacility => "CommandFacility.png",
			EquipmentIconType.AviationPersonnel => "MaintenanceTeam.png",
			EquipmentIconType.AADirector => "AADirector.png",
			EquipmentIconType.Rocket => "RocketArtillery.png",
			EquipmentIconType.SurfaceShipPersonnel => "PicketCrew.png",
			EquipmentIconType.FlyingBoat => "FlyingBoat.png",
			EquipmentIconType.Ration => "Ration.png",
			EquipmentIconType.Supplies => "Supplies.png",
			EquipmentIconType.SpecialAmphibiousTank => "AmphibiousVehicle.png",
			EquipmentIconType.LandBasedAttacker => "LandAttacker.png",
			EquipmentIconType.Interceptor => "Interceptor.png",
			EquipmentIconType.JetBomberKeiun => "JetFightingBomberKeiun.png",
			EquipmentIconType.JetBomberKikka => "JetFightingBomberKikka.png",
			EquipmentIconType.JetBomberHo229 => "JetFightingBomberHo229.png",
			EquipmentIconType.JetFighterShinden => "JetFighterShinden.png",
			EquipmentIconType.TransportMaterial => "TransportMaterials.png",
			EquipmentIconType.SubmarineEquipment => "SubmarineEquipment.png",
			EquipmentIconType.SeaplaneFighter => "SeaplaneFighter.png",
			EquipmentIconType.LandBasedFighter => "ArmyInterceptor.png",
			EquipmentIconType.NightFighter => "NightFighter.png",
			EquipmentIconType.NightAttacker => "NightAttacker.png",
			EquipmentIconType.LandBasedASPatrol => "LandASPatrol.png",
			EquipmentIconType.LandAssaulter => "LandAssaulter.png",
			EquipmentIconType.HeavyBomber => "HeavyBomber.png",
			EquipmentIconType.NightSeaplane => "NightSeaplane.png",
			EquipmentIconType.NightSeaplaneBomber => "NightSeaplaneBomber.png",
			EquipmentIconType.ArmyInfantry => "ArmyInfantry.png",
			EquipmentIconType.SmokeGenerator => "SmokeGenerator.png",
			EquipmentIconType.BarrageBalloon => "BarrageBalloon.png",
			EquipmentIconType.LandBasedFighterJet => "LandBasedFighterJet.png",
			EquipmentIconType.LandBasedFighterShinden => "LandBasedFighterShinden.png",
			EquipmentIconType.NightBomber => "NightBomber.png",

			_ => "Assets/Equipment/Unknown.png",
		};

		string path = Path.Join(basePath, fileName);

		return await GetBitmap(path);
	}

	private static async Task<Bitmap?> GetBitmap(UseItemId iconType)
	{
		const string basePath = "Assets/Game/Common/ItemIcons";
		
		string fileName = iconType switch
		{
			UseItemId.InstantRepair => "common_itemicons_id_1.png",
			UseItemId.InstantConstruction => "common_itemicons_id_2.png",
			UseItemId.DevelopmentMaterial => "common_itemicons_id_3.png",
			UseItemId.ImproveMaterial => "common_itemicons_id_4.png",
			UseItemId.FurnitureBoxSmall => "common_itemicons_id_10.png",
			UseItemId.FurnitureBoxMedium => "common_itemicons_id_11.png",
			UseItemId.FurnitureBoxLarge => "common_itemicons_id_12.png",
			UseItemId.Item => "common_itemicons_id_13.png",
			UseItemId.Senka => "common_itemicons_id_18.png",
			UseItemId.Fuel => "common_itemicons_id_31.png",
			UseItemId.Ammo => "common_itemicons_id_32.png",
			UseItemId.Steel => "common_itemicons_id_33.png",
			UseItemId.Bauxite => "common_itemicons_id_34.png",
			UseItemId.FurnitureCoin => "common_itemicons_id_44.png",
			UseItemId.DockKey => "common_itemicons_id_49.png",
			UseItemId.RepairTeam => "common_itemicons_id_50.png",
			UseItemId.RepairGoddess => "common_itemicons_id_51.png",
			UseItemId.FurnitureFairy => "common_itemicons_id_52.png",
			UseItemId.PortExpensionSet => "common_itemicons_id_53.png",
			UseItemId.MoraleFoodMamiya => "common_itemicons_id_54.png",
			UseItemId.MarriageRingAndPapers => "common_itemicons_id_55.png",
			UseItemId.ValentineChocolate => "common_itemicons_id_56.png",
			UseItemId.Medals => "common_itemicons_id_57.png",
			UseItemId.RemodelBlueprints => "common_itemicons_id_58.png",
			UseItemId.MoraleFoodIrako => "common_itemicons_id_59.png",
			UseItemId.PresentBox => "common_itemicons_id_60.png",
			UseItemId.FirstClassMedal => "common_itemicons_id_61.png",
			UseItemId.Hishimochi => "common_itemicons_id_62.png",
			UseItemId.HeadquartersPersonnel => "common_itemicons_id_63.png",
			UseItemId.ReinforcementExpansion => "common_itemicons_id_64.png",
			UseItemId.PrototypeFlightDeckCatapult => "common_itemicons_id_65.png",
			UseItemId.CombatRation => "common_itemicons_id_66.png",
			UseItemId.UnderwayReplenishment => "common_itemicons_id_67.png",
			UseItemId.Saury => "common_itemicons_id_68.png",
			UseItemId.CannedSaury => "common_itemicons_id_69.png",
			UseItemId.SkilledCrewMember => "common_itemicons_id_70.png",
			UseItemId.NeTypeEngine => "common_itemicons_id_71.png",
			UseItemId.DecorationMaterial => "common_itemicons_id_72.png",
			UseItemId.ConstructionBattalion => "common_itemicons_id_73.png",
			UseItemId.NewModelAircraftBlueprint => "common_itemicons_id_74.png",
			UseItemId.NewModelArtilleryArmamentMaterials => "common_itemicons_id_75.png",
			UseItemId.CombatRationSpecialOnigiri => "common_itemicons_id_76.png",
			UseItemId.NewModelAviationArmamentMaterials => "common_itemicons_id_77.png",
			UseItemId.ActionReport => "common_itemicons_id_78.png",
			UseItemId.StraitMedal => "common_itemicons_id_79.png",
			UseItemId.XmasSelectGiftBox => "common_itemicons_id_80.png",
			UseItemId.ShoGoMedalKou => "common_itemicons_id_81.png",
			UseItemId.ShoGoMedalOtsu => "common_itemicons_id_82.png",
			UseItemId.ShoGoMedalHei => "common_itemicons_id_83.png",
			UseItemId.ShoGoMedalTei => "common_itemicons_id_84.png",
			UseItemId.Rice => "common_itemicons_id_85.png",
			UseItemId.Umeboshi => "common_itemicons_id_86.png",
			UseItemId.Nori => "common_itemicons_id_87.png",
			UseItemId.Tea => "common_itemicons_id_88.png",
			UseItemId.HoushouDinnerTicket => "common_itemicons_id_89.png",
			UseItemId.SetsubunBeans => "common_itemicons_id_90.png",
			UseItemId.EmergencyRepairMaterial => "common_itemicons_id_91.png",
			UseItemId.NewModelRocketDevelopmentMaterials => "common_itemicons_id_92.png",
			UseItemId.Sardine => "common_itemicons_id_93.png",
			UseItemId.NewModelArmamentMaterials => "common_itemicons_id_94.png",
			UseItemId.SubmarineSupplyMaterials => "common_itemicons_id_95.png",
			UseItemId.Pumpkin => "common_itemicons_id_96.png",
			UseItemId.TeruTeruBozu => "common_itemicons_id_97.png",
			UseItemId.SeaColoredRibbon => "common_itemicons_id_98.png",
			UseItemId.WhiteSash => "common_itemicons_id_99.png",
			UseItemId.LatestOverseasWarshipTechnology => "common_itemicons_id_100.png",
			UseItemId.NightSkilledCrewMember => "common_itemicons_id_101.png",
			UseItemId.SpecialAviationRation => "common_itemicons_id_102.png",
			UseItemId.ArsenalExpansionKey => "common_itemicons_id_103.png",
			UseItemId.ArsenalResources => "common_itemicons_id_104.png",
			UseItemId.HangarExpansion => "common_itemicons_id_105.png",

			_ => "",
		};

		string path = Path.Join(basePath, fileName);

		return await GetBitmap(path);
	}

	private static async Task<Bitmap?> GetBitmap(IListId iconType)
	{
		const string basePath = "Assets/Game/Item/IList";

		string fileName = iconType switch
		{
			IListId.StandardInventory => "item_ilist_19.png",
			IListId.ExpandedInventory => "item_ilist_20.png",
			IListId.NumberShort => "item_ilist_28.png",
			IListId.NumberMedium => "item_ilist_29.png",
			IListId.NumberLong => "item_ilist_30.png",

			_ => "",
		};

		string path = Path.Join(basePath, fileName);

		return await GetBitmap(path);
	}

	private static async Task<Bitmap?> GetBitmap(string path)
	{
		if (!File.Exists(path)) return null;

		await using FileStream stream = File.OpenRead(path);
		return new(stream);
	}
}
