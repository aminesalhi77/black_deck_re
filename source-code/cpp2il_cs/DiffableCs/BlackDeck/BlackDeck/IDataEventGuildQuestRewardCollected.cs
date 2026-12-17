namespace BlackDeck;

[NullableContext(1)]
public interface IDataEventGuildQuestRewardCollected : IDataEventBase, IEventBase
{

	public string QuestId
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelItem> Rewards
	{
		 get { } //Length: 0
	}

	public string get_QuestId() { }

	public IReadOnlyList<IDataModelItem> get_Rewards() { }

}

