using ElectronicObserver.Core.Types.Quests;

namespace ElectronicObserver.Core;

public interface IQuestData
{
	/// <summary>
	/// 任務ID
	/// </summary>
	int QuestID { get; }

	/// <summary>
	/// 任務カテゴリ
	/// </summary>
	int Category { get; }

	/// <summary>
	/// 任務出現タイプ
	/// 1=デイリー, 2=ウィークリー, 3=マンスリー, 4=単発, 5=他
	/// </summary>
	int Type { get; }

	/// <summary>
	/// 周期アイコン種別
	/// 1=単発, 2=デイリー, 3=ウィークリー, 6=マンスリー, 7=他(輸送5と空母3,クォータリー), 100+x=イヤーリー(x月-)
	/// </summary>
	int LabelType { get; }

	/// <summary>
	/// 遂行状態
	/// 1=未受領, 2=遂行中, 3=達成
	/// </summary>
	int State { get; set; }

	string Code { get; }

	/// <summary>
	/// Name (Translated)
	/// </summary>
	string Name { get; }

	/// <summary>
	/// Description (Translated)
	/// </summary>
	string Description { get; }

	/// <summary>
	/// 進捗
	/// </summary>
	int Progress { get; }

	QuestResetType GetProgressResetType();
}
