namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SelectorPaymentServicePopUpData : WindowData
{
	[CompilerGenerated]
	private readonly string <ProductId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(2)]
	private readonly string <OfferId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[Nullable(2)]
	private readonly string <Placement>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IDataLootConfig <Bonus>k__BackingField; //Field offset: 0x28

	public IDataLootConfig Bonus
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(2)]
	public string OfferId
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
	}

	[Nullable(2)]
	public string Placement
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
	}

	public string ProductId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SelectorPaymentServicePopUpData(string productId, IDataLootConfig bonus, string placement, string offerId = null) { }

	[CompilerGenerated]
	public IDataLootConfig get_Bonus() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_OfferId() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Placement() { }

	[CompilerGenerated]
	public string get_ProductId() { }

}

