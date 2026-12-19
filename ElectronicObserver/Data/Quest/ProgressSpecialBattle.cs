using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Tasks;
using ElectronicObserver.Data.Battle;

namespace ElectronicObserver.Data.Quest;

[DataContract(Name = "ProgressSpecialBattle")]
public class ProgressSpecialBattle : ProgressBattle
{
	/// <summary>
	/// 対象となるゲージ本数（-1は任意のゲージ）
	/// </summary>
	[DataMember]
	private int GaugeIndex = -1;

	public ProgressSpecialBattle(QuestData quest, int maxCount, string lowestRank, int[] targetArea, bool isBossOnly) : base(quest, maxCount, lowestRank, targetArea, isBossOnly)
	{
	}

	public ProgressSpecialBattle(QuestData quest, int maxCount, string lowestRank, int[] targetArea, bool isBossOnly, int gaugeIndex) : base(quest, maxCount, lowestRank, targetArea, isBossOnly)
	{
		GaugeIndex = gaugeIndex;
	}

	public override void Increment(string rank, int areaID, bool isBoss)
	{
		// 邪悪
		BattleManager bm = KCDatabase.Instance.Battle;
		FleetData? fleet = KCDatabase.Instance.Fleet.Fleets.Values.FirstOrDefault(f => f.IsInSortie);

		if (fleet == null)
		{
			// 出撃中ではない - たぶん UI 操作経由のコール?
			base.Increment(rank, areaID, isBoss);
			return;
		}

		bool isAccepted = QuestConditions.MatchesCondition(QuestID,fleet) ?? false;

		switch (QuestID)
		{
			case 872:   // |872|季|戦果拡張任務！「Z作戦」後段作戦|5-5・6-2・6-5・7-2(第二)ボスS勝利各1|要第一艦隊
				isAccepted = fleet.FleetID == 1 && CheckGaugeIndex72(bm.Compass);
				break;

			case 893:   // |893|季|泊地周辺海域の安全確保を徹底せよ！|1-5・7-1・7-2(第一＆第二)ボスS勝利各3|3エリア達成時点で80%
				isAccepted = CheckGaugeIndex72(bm.Compass);
				break;

			// part of the condition is in QuestConditions.MatchesCondition
			case 928:   //|928|９|歴戦「第十方面艦隊」、全力出撃！|4-2・7-2(第二)・7-3(第二)ボスS勝利各2|要(羽黒/足柄/妙高/高雄/神風)2
				isAccepted = isAccepted && CheckGaugeIndex72(bm.Compass) && CheckGaugeIndex73(bm.Compass);
				break;
		}

		if (isAccepted)
		{
			base.Increment(rank, areaID, isBoss);
		}
	}

	private bool CheckGaugeIndex72(CompassData? compass)
	{
		if (compass is null) return true;

		if (compass.MapAreaID == 7 && compass.MapInfoID == 2)
		{
			switch (compass.CellId)
			{
				case 7:
					return GaugeIndex == 1;
				case 15:
					return GaugeIndex == 2;
				default:
					return false;
			}
		}
		return true;
	}

	private bool CheckGaugeIndex73(CompassData? compass)
	{
		if (compass is null) return true;

		if (compass.MapAreaID == 7 && compass.MapInfoID == 3)
		{
			switch (compass.CellId)
			{
				case 5:
				case 8:
					return GaugeIndex == 1;
				case 18:
				case 23:
				case 24:
				case 25:
					return GaugeIndex == 2;
				default:
					return false;
			}
		}
		return true;
	}


	public override string GetClearCondition()
	{
		var sb = new StringBuilder(base.GetClearCondition());

		if (GaugeIndex != -1)
			sb.AppendFormat(QuestTracking.Instance.GaugeIndex, GaugeIndex);

		return sb.ToString();
	}
}
