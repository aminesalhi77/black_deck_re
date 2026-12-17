namespace BlackDeck;

[NullableContext(1)]
public interface IDataFuseEvent : IDataEventBase, IEventBase
{

	public IReadOnlyList<IDeckCard> FusedCards
	{
		 get { } //Length: 0
	}

	public string FuseId
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDeckCard> get_FusedCards() { }

	public string get_FuseId() { }

}

