namespace BlackDeck;

public interface IDataEventNotificationsReceiveSoftCurrency : IDataEventBase, IEventBase
{

	[Nullable(1)]
	public string EventId
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	public int EventScore
	{
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public string get_EventId() { }

	public int get_EventScore() { }

}

