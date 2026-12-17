namespace BlackDeck;

[NullableContext(1)]
public interface IDataEventNotificationsReceiveEventCurrency : IDataEventBase, IEventBase
{

	public string EventId
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelItem> Items
	{
		 get { } //Length: 0
	}

	public string get_EventId() { }

	public IReadOnlyList<IDataModelItem> get_Items() { }

}

