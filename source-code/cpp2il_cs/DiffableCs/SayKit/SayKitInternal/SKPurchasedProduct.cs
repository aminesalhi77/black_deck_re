namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
[Preserve]
public class SKPurchasedProduct
{
	[CompilerGenerated]
	private string <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <CurrencyCode>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <LocalizedPrice>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <Payload>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private SKPurchaseStore <Store>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <TransactionId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Nullable<SKProductType> <Type>k__BackingField; //Field offset: 0x40

	[JsonProperty("currencyCode")]
	public string CurrencyCode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("productId")]
	public string Id
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("localizedPrice")]
	public string LocalizedPrice
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("payload")]
	public string Payload
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("store")]
	public SKPurchaseStore Store
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("transactionId")]
	public string TransactionId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("productType")]
	public Nullable<SKProductType> Type
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConstructor]
	public SKPurchasedProduct() { }

	[CompilerGenerated]
	public string get_CurrencyCode() { }

	[CompilerGenerated]
	public string get_Id() { }

	[CompilerGenerated]
	public string get_LocalizedPrice() { }

	[CompilerGenerated]
	public string get_Payload() { }

	[CompilerGenerated]
	public SKPurchaseStore get_Store() { }

	[CompilerGenerated]
	public string get_TransactionId() { }

	[CompilerGenerated]
	public Nullable<SKProductType> get_Type() { }

	[CompilerGenerated]
	public void set_CurrencyCode(string value) { }

	[CompilerGenerated]
	public void set_Id(string value) { }

	[CompilerGenerated]
	public void set_LocalizedPrice(string value) { }

	[CompilerGenerated]
	public void set_Payload(string value) { }

	[CompilerGenerated]
	public void set_Store(SKPurchaseStore value) { }

	[CompilerGenerated]
	public void set_TransactionId(string value) { }

	[CompilerGenerated]
	public void set_Type(Nullable<SKProductType> value) { }

}

