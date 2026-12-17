namespace BlackDeck;

[NullableContext(1)]
public interface IDataOfferBase
{

	public string Id
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelItem> Items
	{
		 get { } //Length: 0
	}

	public string get_Id() { }

	public IReadOnlyList<IDataModelItem> get_Items() { }

	public IOfferConfig GetConfig() { }

}

