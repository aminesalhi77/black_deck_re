namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class DataPrice : IDataPrice, ISerializationCallbackReceiver
{
	[SerializeField]
	private string id; //Field offset: 0x10
	[SerializeField]
	private PurchasedCurrency currency; //Field offset: 0x18
	[SerializeField]
	private string price; //Field offset: 0x20
	[SerializeField]
	private PurchasedProduct product; //Field offset: 0x28
	[SerializeField]
	private string amount; //Field offset: 0x30
	[SerializeField]
	private string other; //Field offset: 0x38
	[SerializeField]
	[Space]
	private List<Int32> priceList; //Field offset: 0x40
	private ObscuredInt _obscuredCurrency; //Field offset: 0x48
	private ObscuredString _obscuredPrice; //Field offset: 0x60
	private ObscuredString _obscuredAmount; //Field offset: 0x68

	public override string Amount
	{
		 get { } //Length: 12
	}

	public override PurchasedCurrency Currency
	{
		 get { } //Length: 48
	}

	public override string ID
	{
		 get { } //Length: 8
	}

	public override string Other
	{
		 get { } //Length: 8
	}

	public override string Price
	{
		 get { } //Length: 12
	}

	public override IReadOnlyList<Int32> PriceList
	{
		 get { } //Length: 8
	}

	public override PurchasedProduct Product
	{
		 get { } //Length: 8
	}

	public DataPrice(string id, PurchasedCurrency currency, string price, PurchasedProduct product, string amount, string other, List<Int32> priceList) { }

	public override string get_Amount() { }

	public override PurchasedCurrency get_Currency() { }

	public override string get_ID() { }

	public override string get_Other() { }

	public override string get_Price() { }

	public override IReadOnlyList<Int32> get_PriceList() { }

	public override PurchasedProduct get_Product() { }

	public override int GetPriceWithShift(IReadOnlyDictionary<String, Int32> shifts) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

