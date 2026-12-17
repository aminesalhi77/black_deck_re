namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
[Preserve]
public class SKFetchProduct
{
	[CompilerGenerated]
	private SKProduct[] <Products>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private SKBillingError <Error>k__BackingField; //Field offset: 0x18

	[JsonProperty("error")]
	public SKBillingError Error
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("products")]
	public SKProduct[] Products
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConstructor]
	public SKFetchProduct() { }

	[CompilerGenerated]
	public SKBillingError get_Error() { }

	[CompilerGenerated]
	public SKProduct[] get_Products() { }

	[CompilerGenerated]
	public void set_Error(SKBillingError value) { }

	[CompilerGenerated]
	public void set_Products(SKProduct[] value) { }

}

