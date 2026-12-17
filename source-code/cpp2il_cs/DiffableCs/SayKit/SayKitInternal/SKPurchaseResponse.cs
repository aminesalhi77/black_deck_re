namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
[Preserve]
public class SKPurchaseResponse
{
	[CompilerGenerated]
	private bool <Success>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private SKPurchasedProduct <PurchasedProduct>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private SKBillingError <Error>k__BackingField; //Field offset: 0x20

	[JsonProperty("error")]
	public SKBillingError Error
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("details")]
	public SKPurchasedProduct PurchasedProduct
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("success")]
	public bool Success
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[JsonConstructor]
	public SKPurchaseResponse() { }

	[CompilerGenerated]
	public SKBillingError get_Error() { }

	[CompilerGenerated]
	public SKPurchasedProduct get_PurchasedProduct() { }

	[CompilerGenerated]
	public bool get_Success() { }

	[CompilerGenerated]
	public void set_Error(SKBillingError value) { }

	[CompilerGenerated]
	public void set_PurchasedProduct(SKPurchasedProduct value) { }

	[CompilerGenerated]
	public void set_Success(bool value) { }

}

