namespace BlackDeck;

public interface IDataEventDeckChanged : IDataEventBase, IEventBase
{

	[Nullable(1)]
	public string ChangedDeckId
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public string get_ChangedDeckId() { }

}

