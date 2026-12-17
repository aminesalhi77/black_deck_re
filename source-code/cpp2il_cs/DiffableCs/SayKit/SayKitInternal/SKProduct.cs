namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
[Preserve]
public class SKProduct
{
	[CompilerGenerated]
	private string <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private SKProductType <Type>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <Description>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private float <Price>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <CurrencyCode>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <IsSayPayAvailable>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <LocalizedPrice>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private string <SubscriptionPeriod>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private SKProductDiscount[] <SubscriptionDiscounts>k__BackingField; //Field offset: 0x58

	[JsonProperty("currencyCode")]
	public string CurrencyCode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("description")]
	public string Description
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("id")]
	public string Id
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("isSayPayAvailable")]
	public bool IsSayPayAvailable
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[JsonProperty("localizedPrice")]
	public string LocalizedPrice
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("name")]
	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("price")]
	public float Price
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CanBeNull]
	[JsonProperty("subscriptionDiscounts")]
	public SKProductDiscount[] SubscriptionDiscounts
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CanBeNull]
	[JsonProperty("subscriptionPeriod")]
	public string SubscriptionPeriod
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("type")]
	public SKProductType Type
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConstructor]
	public SKProduct() { }

	[CompilerGenerated]
	public string get_CurrencyCode() { }

	[CompilerGenerated]
	public string get_Description() { }

	[CompilerGenerated]
	public string get_Id() { }

	[CompilerGenerated]
	public bool get_IsSayPayAvailable() { }

	[CompilerGenerated]
	public string get_LocalizedPrice() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public float get_Price() { }

	[CompilerGenerated]
	public SKProductDiscount[] get_SubscriptionDiscounts() { }

	[CompilerGenerated]
	public string get_SubscriptionPeriod() { }

	[CompilerGenerated]
	public SKProductType get_Type() { }

	[CompilerGenerated]
	public void set_CurrencyCode(string value) { }

	[CompilerGenerated]
	public void set_Description(string value) { }

	[CompilerGenerated]
	public void set_Id(string value) { }

	[CompilerGenerated]
	public void set_IsSayPayAvailable(bool value) { }

	[CompilerGenerated]
	public void set_LocalizedPrice(string value) { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_Price(float value) { }

	[CompilerGenerated]
	public void set_SubscriptionDiscounts(SKProductDiscount[] value) { }

	[CompilerGenerated]
	public void set_SubscriptionPeriod(string value) { }

	[CompilerGenerated]
	public void set_Type(SKProductType value) { }

}

