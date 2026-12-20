using System.ComponentModel.DataAnnotations;
using ElectronicObserver.Avalonia.UseItemViewer;

namespace ElectronicObserver.Window.Settings.SubWindow.Headquarters;

public enum HeadquartersItem
{
	[Display(ResourceType = typeof(HeadquartersResources), Name = "ItemNameName")]
	Name,

	[Display(ResourceType = typeof(HeadquartersResources), Name = "ItemNameComment")]
	Comment,

	[Display(ResourceType = typeof(HeadquartersResources), Name = "ItemNameHQLevel")]
	HeadquartersLevel,

	[Display(ResourceType = typeof(HeadquartersResources), Name = "ItemNameShipSlots")]
	ShipSlots,

	[Display(ResourceType = typeof(HeadquartersResources), Name = "ItemNameEquipmentSlots")]
	EquipmentSlots,

	[Display(ResourceType = typeof(UseItemResources), Name = "InstantRepair")]
	InstantRepair,

	[Display(ResourceType = typeof(UseItemResources), Name = "InstantConstruction")]
	InstantConstruction,

	[Display(ResourceType = typeof(UseItemResources), Name = "DevelopmentMaterial")]
	DevelopmentMaterial,

	[Display(ResourceType = typeof(UseItemResources), Name = "ImproveMaterial")]
	ImprovementMaterial,

	[Display(ResourceType = typeof(UseItemResources), Name = "FurnitureCoin")]
	FurnitureCoins,

	[Display(ResourceType = typeof(UseItemResources), Name = "Fuel")]
	Fuel,

	[Display(ResourceType = typeof(UseItemResources), Name = "Ammo")]
	Ammo,

	[Display(ResourceType = typeof(UseItemResources), Name = "Steel")]
	Steel,

	[Display(ResourceType = typeof(UseItemResources), Name = "Bauxite")]
	Bauxite,

	[Display(ResourceType = typeof(HeadquartersResources), Name = "ItemNameOtherItem")]
	OtherItem,

	[Display(ResourceType = typeof(HeadquartersResources), Name = "SenkaSession")]
	SenkaSession,

	[Display(ResourceType = typeof(HeadquartersResources), Name = "SenkaDay")]
	SenkaDay,

	[Display(ResourceType = typeof(HeadquartersResources), Name = "SenkaMonth")]
	SenkaMonth,
}
