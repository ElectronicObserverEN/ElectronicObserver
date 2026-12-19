using CommunityToolkit.Mvvm.ComponentModel;

namespace ElectronicObserver.Avalonia.ShipGroup;

public class ShipGroupTranslationViewModel : ObservableObject
{
	public new void OnPropertyChanged(string? propertyName = null) 
		=> base.OnPropertyChanged(propertyName);

	public string Title => ShipGroupResources.Instance.Title;

	public string ShipView_ShipType => ShipGroupResources.Instance.ShipView_ShipType;
	public string ShipView_Name => ShipGroupResources.Instance.ShipView_Name;
	public string ShipView_NextRemodel => ShipGroupResources.Instance.ShipView_NextRemodel;

	public string ShipView_Fuel => ShipGroupResources.Instance.Fuel;
	public string ShipView_Ammo => ShipGroupResources.Instance.Ammo;
	public string ShipView_Slot1 => ShipGroupResources.Instance.ShipView_Slot1;
	public string ShipView_Slot2 => ShipGroupResources.Instance.ShipView_Slot2;
	public string ShipView_Slot3 => ShipGroupResources.Instance.ShipView_Slot3;
	public string ShipView_Slot4 => ShipGroupResources.Instance.ShipView_Slot4;
	public string ShipView_Slot5 => ShipGroupResources.Instance.ShipView_Slot5;
	public string ShipView_ExpansionSlot => ShipGroupResources.Instance.Expansion;

	public string ShipView_Aircraft1 => ShipGroupResources.Instance.Planes + " 1";
	public string ShipView_Aircraft2 => ShipGroupResources.Instance.Planes + " 2";
	public string ShipView_Aircraft3 => ShipGroupResources.Instance.Planes + " 3";
	public string ShipView_Aircraft4 => ShipGroupResources.Instance.Planes + " 4";
	public string ShipView_Aircraft5 => ShipGroupResources.Instance.Planes + " 5";
	public string ShipView_AircraftTotal => ShipGroupResources.Instance.Planes + ShipGroupResources.Instance.Total;

	public string ShipView_Fleet => ShipGroupResources.Instance.ShipView_Fleet;
	public string ShipView_RepairTime => ShipGroupResources.Instance.ShipView_RepairTime;
	public string ShipView_RepairSteel => ShipGroupResources.Instance.ShipView_RepairSteel;
	public string ShipView_RepairFuel => ShipGroupResources.Instance.ShipView_RepairFuel;

	public string ShipView_Firepower => ShipGroupResources.Instance.Firepower;
	public string ShipView_FirepowerRemain => ShipGroupResources.Instance.Firepower + ShipGroupResources.Instance.ModRemaining;
	public string ShipView_FirepowerTotal => ShipGroupResources.Instance.Firepower + ShipGroupResources.Instance.Total;

	public string ShipView_Torpedo => ShipGroupResources.Instance.Torpedo;
	public string ShipView_TorpedoRemain => ShipGroupResources.Instance.Torpedo + ShipGroupResources.Instance.ModRemaining;
	public string ShipView_TorpedoTotal => ShipGroupResources.Instance.Torpedo + ShipGroupResources.Instance.Total;

	public string ShipView_AA => ShipGroupResources.Instance.AntiAir;
	public string ShipView_AARemain => ShipGroupResources.Instance.AntiAir + ShipGroupResources.Instance.ModRemaining;
	public string ShipView_AATotal => ShipGroupResources.Instance.AntiAir + ShipGroupResources.Instance.Total;

	public string ShipView_Armor => ShipGroupResources.Instance.Armor;
	public string ShipView_ArmorRemain => ShipGroupResources.Instance.Armor + ShipGroupResources.Instance.ModRemaining;
	public string ShipView_ArmorTotal => ShipGroupResources.Instance.Armor + ShipGroupResources.Instance.Total;

	public string ShipView_ASW => ShipGroupResources.Instance.ASW;
	public string ShipView_ASWTotal => ShipGroupResources.Instance.ASW + ShipGroupResources.Instance.Total;

	public string ShipView_Evasion => ShipGroupResources.Instance.Evasion;
	public string ShipView_EvasionTotal => ShipGroupResources.Instance.Evasion + ShipGroupResources.Instance.Total;

	public string ShipView_LOS => ShipGroupResources.Instance.LoS;
	public string ShipView_LOSTotal => ShipGroupResources.Instance.LoS + ShipGroupResources.Instance.Total;

	public string ShipView_Luck => ShipGroupResources.Instance.Luck;
	public string ShipView_LuckRemain => ShipGroupResources.Instance.Luck + ShipGroupResources.Instance.ModRemaining;
	public string ShipView_LuckTotal => ShipGroupResources.Instance.Luck + ShipGroupResources.Instance.Total;

	public string ShipView_BomberTotal => ShipGroupResources.Instance.Bombers + ShipGroupResources.Instance.Total;
	public string ShipView_Speed => ShipGroupResources.Instance.Speed;
	public string ShipView_Range => ShipGroupResources.Instance.Range;

	public string ShipView_AirBattlePower => ShipGroupResources.Instance.Air + ShipGroupResources.Instance.Power;
	public string ShipView_ShellingPower => ShipGroupResources.Instance.Shelling + ShipGroupResources.Instance.Power;
	public string ShipView_AircraftPower => ShipGroupResources.Instance.Bombing + ShipGroupResources.Instance.Power;
	public string ShipView_AntiSubmarinePower => ShipGroupResources.Instance.ASW + ShipGroupResources.Instance.Power;
	public string ShipView_TorpedoPower => ShipGroupResources.Instance.Torpedo + ShipGroupResources.Instance.Power;
	public string ShipView_NightBattlePower => ShipGroupResources.Instance.ShipView_NightBattlePower;

	public string ShipView_Locked => ShipGroupResources.Instance.Lock;
	public string ShipView_SallyArea => ShipGroupResources.Instance.ShipView_SallyArea;

	public string SortId => ShipGroupResources.Instance.SortId;
	public string RepairTimeUnit => ShipGroupResources.Instance.RepairTimeUnit;

	public string MenuMember_AddToGroup => ShipGroupResources.Instance.MenuMember_AddToGroup;
	public string MenuMember_CreateGroup => ShipGroupResources.Instance.MenuMember_CreateGroup;
	public string MenuMember_Exclude => ShipGroupResources.Instance.MenuMember_Exclude;
	public string MenuMember_Filter => ShipGroupResources.Instance.MenuMember_Filter;
	public string MenuMember_ColumnFilter => ShipGroupResources.Instance.MenuMember_ColumnFilter;
	public string MenuMember_SortOrder => ShipGroupResources.Instance.MenuMember_SortOrder;
	public string MenuMember_CSVOutput => ShipGroupResources.Instance.MenuMember_CSVOutput;

	public string MenuGroup_Add => ShipGroupResources.Instance.MenuGroup_Add;
	public string MenuGroup_Copy => ShipGroupResources.Instance.MenuGroup_Copy;
	public string MenuGroup_Rename => ShipGroupResources.Instance.MenuGroup_Rename;
	public string MenuGroup_Delete => ShipGroupResources.Instance.MenuGroup_Delete;
	public string MenuGroup_AutoUpdate => ShipGroupResources.Instance.MenuGroup_AutoUpdate;
	public string MenuGroup_ShowStatusBar => ShipGroupResources.Instance.MenuGroup_ShowStatusBar;

	public string DialogGroupAddTitle => ShipGroupResources.Instance.DialogGroupAddTitle;
	public string DialogGroupAddDescription => ShipGroupResources.Instance.DialogGroupAddDescription;
	public string DialogGroupCopyTitle => ShipGroupResources.Instance.DialogGroupCopyTitle;
	public string DialogGroupCopyDescription => ShipGroupResources.Instance.DialogGroupCopyDescription;
	public string DialogGroupDeleteTitle => ShipGroupResources.Instance.DialogGroupDeleteTitle;
	public string DialogGroupDeleteDescription => ShipGroupResources.Instance.DialogGroupDeleteDescription;
	public string DialogGroupRenameTitle => ShipGroupResources.Instance.DialogGroupRenameTitle;
	public string DialogGroupRenameDescription => ShipGroupResources.Instance.DialogGroupRenameDescription;

	public string DataGridSettings => ShipGroupResources.Instance.DataGridSettings;
}
