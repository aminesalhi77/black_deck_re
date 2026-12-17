namespace BlackDeck;

[NullableContext(1)]
public interface IDataEventOfferPurchased : IDataEventBase, IEventBase
{

	public string OfferId
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelItem> Rewards
	{
		 get { } //Length: 0
	}

	public string get_OfferId() { }

	public IReadOnlyList<IDataModelItem> get_Rewards() { }

}

