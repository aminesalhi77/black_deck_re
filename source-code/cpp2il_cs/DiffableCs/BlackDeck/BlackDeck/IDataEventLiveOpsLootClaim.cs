namespace BlackDeck;

[NullableContext(1)]
public interface IDataEventLiveOpsLootClaim : IDataEventBase, IEventBase
{

	public string EventId
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelItem> Loot
	{
		 get { } //Length: 0
	}

	public string get_EventId() { }

	public IReadOnlyList<IDataModelItem> get_Loot() { }

}

