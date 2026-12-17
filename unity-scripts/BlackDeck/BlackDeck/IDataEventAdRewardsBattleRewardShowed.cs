using System.Collections.Generic;

namespace BlackDeck;

public interface IDataEventAdRewardsBattleRewardShowed : IDataEventBase, IEventBase
{
	IReadOnlyList<IDataModelItem> Rewards { get; }

	IReadOnlyList<IDataModelItem> ApplyRewards { get; }

	string LootTag { get; }
}
