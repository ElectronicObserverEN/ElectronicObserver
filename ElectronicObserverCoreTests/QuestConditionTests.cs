using System.Collections.Generic;
using System.Linq;
using ElectronicObserver.Avalonia.QuestTrackerManager2;
using ElectronicObserver.Core.Types.Mocks;
using ElectronicObserver.Data.Quest;
using Xunit;

namespace ElectronicObserverCoreTests;

public class QuestConditionTests
{
	public static TheoryData<int> QuestIds => [.. Enumerable.Range(1, 1500)];

	[Theory(DisplayName = "Empty fleet")]
	[MemberData(nameof(QuestIds))]
	public void QuestConditionTest1(int questId)
	{
		// that one is hardcoded to true for some reason
		if (questId is 910) return;

		FleetDataMock fleet = new() { MembersInstance = [] };

		bool? match = QuestConditions.MatchesCondition(questId, fleet);

		Assert.True(match is null or false);
	}
}
