using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Tasks;

namespace ElectronicObserver.Data.Quest;

/// <summary>
/// 戦闘系の任務の進捗を管理します。
/// </summary>
[DataContract(Name = "ProgressBattle")]
public class ProgressBattle(QuestData quest, int maxCount, string lowestRank, int[] targetArea, bool isBossOnly)
	: ProgressData(quest, maxCount)
{

	/// <summary>
	/// 条件を満たす最低ランク
	/// </summary>
	[DataMember]
	private int LowestRank { get; set; } = (int)Constants.GetWinRank(lowestRank);

	/// <summary>
	/// 対象となる海域
	/// </summary>
	[DataMember]
	private HashSet<int>? TargetArea { get; set; } = targetArea switch
	{
		null => null,
		_ => new HashSet<int>(targetArea),
	};

	/// <summary>
	/// ボス限定かどうか
	/// </summary>
	[DataMember]
	private bool IsBossOnly { get; set; } = isBossOnly;


	public virtual void Increment(string rank, int areaID, bool isBoss)
	{

		if (TargetArea != null && !TargetArea.Contains(areaID))
			return;

		if ((int)Constants.GetWinRank(rank) < LowestRank)
			return;

		if (IsBossOnly && !isBoss)
			return;


		Increment();
	}



	public override string GetClearCondition()
	{
		StringBuilder sb = new StringBuilder();
		if (TargetArea != null)
		{
			sb.Append(string.Join("・", TargetArea.OrderBy(s => s).Select(s => string.Format("{0}-{1}", s / 10, s % 10))));
		}
		if (IsBossOnly)
		{
			sb.Append(QuestTracking.Instance.ClearConditionBoss);
		}

		switch (LowestRank)
		{
			case 0:
				sb.Append(QuestTracking.Instance.ClearConditionClear);
				break;
			case 1:
			default:
				sb.Append(QuestTracking.Instance.ClearConditionBattle);
				break;
			case 2:
			case 3:
				sb.Append(Constants.GetWinRank((BattleRank)LowestRank) + QuestTracking.Instance.ClearConditionOrHigher);
				break;
			case 4:
				sb.Append(QuestTracking.Instance.ClearConditionVictories);
				break;
			case 5:
			case 6:
			case 7:
				sb.Append(Constants.GetWinRank((BattleRank)LowestRank) + QuestTracking.Instance.ClearConditionRankVictories);
				break;
		}
		sb.Append(ProgressMax);

		return sb.ToString();
	}
}
