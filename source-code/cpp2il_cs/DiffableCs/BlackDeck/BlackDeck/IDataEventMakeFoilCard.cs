namespace BlackDeck;

[NullableContext(1)]
public interface IDataEventMakeFoilCard : IDataEventBase, IEventBase
{

	public IDataModelCard CardModel
	{
		 get { } //Length: 0
	}

	public int FoilCardsCount
	{
		 get { } //Length: 0
	}

	public bool IsMigration
	{
		 get { } //Length: 0
	}

	public string Source
	{
		 get { } //Length: 0
	}

	public IDataModelCard get_CardModel() { }

	public int get_FoilCardsCount() { }

	public bool get_IsMigration() { }

	public string get_Source() { }

}

