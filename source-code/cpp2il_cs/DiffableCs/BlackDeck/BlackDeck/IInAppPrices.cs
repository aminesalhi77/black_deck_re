namespace BlackDeck;

[NullableContext(1)]
public interface IInAppPrices
{

	public string Id
	{
		 get { } //Length: 0
	}

	public float Price
	{
		 get { } //Length: 0
	}

	public string get_Id() { }

	public float get_Price() { }

}

