namespace BlackDeck;

[NullableContext(1)]
public interface IConfigMarketPriceSelector
{

	public string Id
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigMarketPriceWeight> PriceInfo
	{
		 get { } //Length: 0
	}

	public string get_Id() { }

	public IReadOnlyList<IConfigMarketPriceWeight> get_PriceInfo() { }

}

