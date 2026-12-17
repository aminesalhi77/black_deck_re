using System.Collections.Generic;

namespace BlackDeck.Data;

public class DataEventAdRewardsBattleRewardShowed : IDataEventAdRewardsBattleRewardShowed, IDataEventBase, IEventBase
{
	public IReadOnlyList<IDataModelItem> Rewards;

	public IReadOnlyList<IDataModelItem> ApplyRewards;

	public string LootTag;

	IReadOnlyList<IDataModelItem> IDataEventAdRewardsBattleRewardShowed.Rewards => null;

	IReadOnlyList<IDataModelItem> IDataEventAdRewardsBattleRewardShowed.ApplyRewards => null;

	string IDataEventAdRewardsBattleRewardShowed.LootTag => null;
}
