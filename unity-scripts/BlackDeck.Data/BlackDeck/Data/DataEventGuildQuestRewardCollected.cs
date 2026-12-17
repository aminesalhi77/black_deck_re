using System.Collections.Generic;

namespace BlackDeck.Data;

public sealed class DataEventGuildQuestRewardCollected : IDataEventGuildQuestRewardCollected, IDataEventBase, IEventBase
{
	public string QuestId { get; }

	public IReadOnlyList<IDataModelItem> Rewards { get; }

	public DataEventGuildQuestRewardCollected(string questId, IReadOnlyList<IDataModelItem> rewards)
	{
	}
}
