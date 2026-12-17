using System.Collections.Generic;

namespace BlackDeck;

public interface IDataEventGuildQuestRewardCollected : IDataEventBase, IEventBase
{
	string QuestId { get; }

	IReadOnlyList<IDataModelItem> Rewards { get; }
}
