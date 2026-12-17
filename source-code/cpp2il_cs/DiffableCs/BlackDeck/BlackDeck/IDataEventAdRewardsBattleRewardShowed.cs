namespace BlackDeck;

[NullableContext(1)]
public interface IDataEventAdRewardsBattleRewardShowed : IDataEventBase, IEventBase
{

	public IReadOnlyList<IDataModelItem> ApplyRewards
	{
		 get { } //Length: 0
	}

	public string LootTag
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelItem> Rewards
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelItem> get_ApplyRewards() { }

	public string get_LootTag() { }

	public IReadOnlyList<IDataModelItem> get_Rewards() { }

}

