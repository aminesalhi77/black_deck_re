namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataEventAdRewardsBattleRewardShowed : IDataEventAdRewardsBattleRewardShowed, IDataEventBase, IEventBase
{
	public IReadOnlyList<IDataModelItem> Rewards; //Field offset: 0x10
	public IReadOnlyList<IDataModelItem> ApplyRewards; //Field offset: 0x18
	public string LootTag; //Field offset: 0x20

	private override IReadOnlyList<IDataModelItem> BlackDeck.IDataEventAdRewardsBattleRewardShowed.ApplyRewards
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.IDataEventAdRewardsBattleRewardShowed.LootTag
	{
		private get { } //Length: 8
	}

	private override IReadOnlyList<IDataModelItem> BlackDeck.IDataEventAdRewardsBattleRewardShowed.Rewards
	{
		private get { } //Length: 8
	}

	public DataEventAdRewardsBattleRewardShowed() { }

	private override IReadOnlyList<IDataModelItem> BlackDeck.IDataEventAdRewardsBattleRewardShowed.get_ApplyRewards() { }

	private override string BlackDeck.IDataEventAdRewardsBattleRewardShowed.get_LootTag() { }

	private override IReadOnlyList<IDataModelItem> BlackDeck.IDataEventAdRewardsBattleRewardShowed.get_Rewards() { }

}

