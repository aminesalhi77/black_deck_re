namespace BlackDeck;

public interface IDataEventDeckCreated : IDataEventBase, IEventBase
{

	[Nullable(1)]
	public string DeckId
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	public bool IsGodsDeck
	{
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public string get_DeckId() { }

	public bool get_IsGodsDeck() { }

}

