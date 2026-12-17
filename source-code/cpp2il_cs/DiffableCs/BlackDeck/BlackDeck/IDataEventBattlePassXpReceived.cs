namespace BlackDeck;

public interface IDataEventBattlePassXpReceived : IDataEventBase, IEventBase
{

	[Nullable(1)]
	public string EventId
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public string get_EventId() { }

}

