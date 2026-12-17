namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
[Preserve]
public class SKPurchasedProductsInfo
{
	[CompilerGenerated]
	private String[] <ProductIds>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private SKInAppSubscription[] <ActiveSubscriptions>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private String[] <ExpiredSubscriptions>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private SKBillingError <Error>k__BackingField; //Field offset: 0x28

	[JsonProperty("activeSubscriptions")]
	public SKInAppSubscription[] ActiveSubscriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("error")]
	public SKBillingError Error
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("expiredSubscriptions")]
	public String[] ExpiredSubscriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("inApps")]
	public String[] ProductIds
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConstructor]
	public SKPurchasedProductsInfo() { }

	[CompilerGenerated]
	public SKInAppSubscription[] get_ActiveSubscriptions() { }

	[CompilerGenerated]
	public SKBillingError get_Error() { }

	[CompilerGenerated]
	public String[] get_ExpiredSubscriptions() { }

	[CompilerGenerated]
	public String[] get_ProductIds() { }

	[CompilerGenerated]
	public void set_ActiveSubscriptions(SKInAppSubscription[] value) { }

	[CompilerGenerated]
	public void set_Error(SKBillingError value) { }

	[CompilerGenerated]
	public void set_ExpiredSubscriptions(String[] value) { }

	[CompilerGenerated]
	public void set_ProductIds(String[] value) { }

}

