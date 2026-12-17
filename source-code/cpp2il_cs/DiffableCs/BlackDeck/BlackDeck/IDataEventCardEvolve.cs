namespace BlackDeck;

[NullableContext(1)]
public interface IDataEventCardEvolve : IDataEventBase, IEventBase
{

	public IDeckCard Card
	{
		 get { } //Length: 0
	}

	public IDeckCard OldCard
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

	public IDeckCard get_Card() { }

	public IDeckCard get_OldCard() { }

	public List<ICardBase> get_Sacrifices() { }

	public List<IDeckCard> get_SacrificesCards() { }

}

