namespace BlackDeck;

[Nullable(0)]
[NullableContext(2)]
public class OfferPurchaseRequest : PurchaseRequestBase
{
	[CompilerGenerated]
	private readonly NetworkInventoryItem <NetworkInventoryItem>k__BackingField; //Field offset: 0x60

	public NetworkInventoryItem NetworkInventoryItem
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[JsonConstructor]
	public OfferPurchaseRequest() { }

	[NullableContext(1)]
	public OfferPurchaseRequest(string itemId, NetworkInventoryItem item = null) { }

	[CompilerGenerated]
	public NetworkInventoryItem get_NetworkInventoryItem() { }

}

