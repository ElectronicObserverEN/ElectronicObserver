using Avalonia.Data.Converters;
using ElectronicObserver.Avalonia.UiBlocker.Resources;

namespace ElectronicObserver.Avalonia.UiBlocker;

public static class Converters
{
	public static FuncValueConverter<PositionPreset, string> PositionPresetToDisplayConverter { get; }
		= new(ToDisplay);

	public static string ToDisplay(this PositionPreset preset) => preset switch
	{
		PositionPreset.Custom => PositionPresetResources.Instance.Custom,
		PositionPreset.Advance => PositionPresetResources.Instance.Advance,
		PositionPreset.Retreat => PositionPresetResources.Instance.Retreat,
		PositionPreset.LineAhead => PositionPresetResources.Instance.LineAhead,
		PositionPreset.DoubleLine => PositionPresetResources.Instance.DoubleLine,
		PositionPreset.Diamond => PositionPresetResources.Instance.Diamond,
		PositionPreset.Echelon => PositionPresetResources.Instance.Echelon,
		PositionPreset.EchelonEvent => PositionPresetResources.Instance.EchelonEvent,
		PositionPreset.LineAbreast => PositionPresetResources.Instance.LineAbreast,
		PositionPreset.LineAbreastEvent => PositionPresetResources.Instance.LineAbreastEvent,
		PositionPreset.Vanguard => PositionPresetResources.Instance.Vanguard,
		PositionPreset.FirstPatrolFormation => PositionPresetResources.Instance.FirstPatrolFormation,
		PositionPreset.SecondPatrolFormation => PositionPresetResources.Instance.SecondPatrolFormation,
		PositionPreset.ThirdPatrolFormation => PositionPresetResources.Instance.ThirdPatrolFormation,
		PositionPreset.FourthPatrolFormation => PositionPresetResources.Instance.FourthPatrolFormation,
		PositionPreset.Fullscreen => PositionPresetResources.Instance.Fullscreen,

		_ => "???",
	};

	public static FuncValueConverter<UiBlockerTrigger, string> UiBlockerTriggerToDisplayConverter { get; }
		= new(ToDisplay);

	public static string ToDisplay(this UiBlockerTrigger trigger) => trigger switch
	{
		UiBlockerTrigger.Port => UiBlockerTriggerResources.Instance.Port,
		UiBlockerTrigger.SortieAdvance => UiBlockerTriggerResources.Instance.SortieAdvance,
		UiBlockerTrigger.BattleStarted => UiBlockerTriggerResources.Instance.BattleStarted,
		UiBlockerTrigger.BattleEnded => UiBlockerTriggerResources.Instance.BattleEnded,

		_ => "???",
	};

	public static FuncValueConverter<ConditionType, string> ConditionTypeToDisplayConverter { get; } = new(ToDisplay);

	public static string ToDisplay(this ConditionType condition) => condition switch
	{
		ConditionType.CanShipSink => ConditionTypeResources.Instance.CanShipSink,
		ConditionType.DoubleLineTouch => ConditionTypeResources.Instance.DoubleLineTouch,
		ConditionType.EchelonTouch => ConditionTypeResources.Instance.EchelonTouch,
		ConditionType.SecondPatrolFormationTouch => ConditionTypeResources.Instance.SecondPatrolFormationTouch,
		ConditionType.FourthPatrolFormationTouch => ConditionTypeResources.Instance.FourthPatrolFormationTouch,
		ConditionType.IsBattleNode => ConditionTypeResources.Instance.IsBattleNode,
		ConditionType.IsBoss => ConditionTypeResources.Instance.IsBoss,
		ConditionType.IsEvent => ConditionTypeResources.Instance.IsEvent,
		ConditionType.IsCombinedFleet => ConditionTypeResources.Instance.IsCombinedFleet,
		ConditionType.BattleRankAtMost => ConditionTypeResources.Instance.BattleRankAtMost,
		ConditionType.BattleRankAtLeast => ConditionTypeResources.Instance.BattleRankAtLeast,
		ConditionType.Location => ConditionTypeResources.Instance.Location,

		_ => "???",
	};
}
