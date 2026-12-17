namespace BlackDeck;

[NullableContext(1)]
public interface IDataPrice
{

	public string Amount
	{
		 get { } //Length: 0
	}

	public PurchasedCurrency Currency
	{
		 get { } //Length: 0
	}

	public string ID
	{
		 get { } //Length: 0
	}

	public string Other
	{
		 get { } //Length: 0
	}

	public string Price
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<Int32> PriceList
	{
		 get { } //Length: 0
	}

	public PurchasedProduct Product
	{
		 get { } //Length: 0
	}

	public string get_Amount() { }

	public PurchasedCurrency get_Currency() { }

	public string get_ID() { }

	public string get_Other() { }

	public string get_Price() { }

	public IReadOnlyList<Int32> get_PriceList() { }

	public PurchasedProduct get_Product() { }

	public int GetPriceWithShift(IReadOnlyDictionary<String, Int32> shifts) { }

}

