namespace BlackDeck;

[NullableContext(1)]
public interface IDataEventCardTraitify : IDataEventBase, IEventBase
{

	public string CardId
	{
		 get { } //Length: 0
	}

	public List<ICardBase> Sacrifices
	{
		 get { } //Length: 0
	}

	public List<IDeckCard> SacrificesCards
	{
		 get { } //Length: 0
	}

	public string get_CardId() { }

	public List<ICardBase> get_Sacrifices() { }

	public List<IDeckCard> get_SacrificesCards() { }

}

