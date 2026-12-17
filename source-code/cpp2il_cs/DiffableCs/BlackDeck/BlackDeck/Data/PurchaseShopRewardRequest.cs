namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(2)]
public class PurchaseShopRewardRequest : BaseRewardClaimRequest<PurchaseShopRewardRequest, PurchaseShopRewardRequestResult>
{
	[CompilerGenerated]
	private readonly NetworkInventoryItem <NetworkInventoryItem>k__BackingField; //Field offset: 0x58
	public bool IsAdReward; //Field offset: 0x60
	public int Amount; //Field offset: 0x64
	[Nullable(1)]
	public string PackId; //Field offset: 0x68

	public NetworkInventoryItem NetworkInventoryItem
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PurchaseShopRewardRequest(SourceData source, NetworkInventoryItem networkInventoryItem = null) { }

	[CompilerGenerated]
	public NetworkInventoryItem get_NetworkInventoryItem() { }

}

