namespace SayKitInternal;

[Preserve]
public class SKPurchaseOptions
{
	[CompilerGenerated]
	private Nullable<SKPurchaseStore> <Store>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsOfferPersonalized>k__BackingField; //Field offset: 0x18

	public bool IsOfferPersonalized
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[JsonProperty("store")]
	public Nullable<SKPurchaseStore> Store
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConstructor]
	public SKPurchaseOptions() { }

	[CompilerGenerated]
	public bool get_IsOfferPersonalized() { }

	[CompilerGenerated]
	public Nullable<SKPurchaseStore> get_Store() { }

	[CompilerGenerated]
	public void set_IsOfferPersonalized(bool value) { }

	[CompilerGenerated]
	public void set_Store(Nullable<SKPurchaseStore> value) { }

}

