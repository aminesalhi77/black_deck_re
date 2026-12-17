namespace BlackDeck;

[NullableContext(1)]
public interface IDataEventCardLevelUp : IDataEventBase, IEventBase
{

	public string CardId
	{
		 get { } //Length: 0
	}

	public IDataModelCard OldCard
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

	public string Source
	{
		 get { } //Length: 0
	}

	public string get_CardId() { }

	public IDataModelCard get_OldCard() { }

	public List<ICardBase> get_Sacrifices() { }

	public List<IDeckCard> get_SacrificesCards() { }

	public string get_Source() { }

}

