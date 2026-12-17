namespace BlackDeck;

public interface IDataEventNotificationsReceiveBattlePassExp : IDataEventBase, IEventBase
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

	public SourceData Source
	{
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public string get_EventId() { }

	public int get_EventScore() { }

	public SourceData get_Source() { }

}

