namespace BlackDeck;

[NullableContext(1)]
public interface IDataEventCardAscension : IDataEventBase, IEventBase
{

	public string CardId
	{
		 get { } //Length: 0
	}

	public IDeckCard OldCard
	{
		 get { } //Length: 0
	}

	public string get_CardId() { }

	public IDeckCard get_OldCard() { }

}

