namespace BlackDeck;

public struct SubscriptionIAPData
{
	[Nullable(1)]
	public string productId; //Field offset: 0x0
	public int isSubscribed; //Field offset: 0x8
	public int isCancelled; //Field offset: 0xC
	public int isExpired; //Field offset: 0x10
	public int isFreeTrial; //Field offset: 0x14
	public int isAutoRenewing; //Field offset: 0x18

}

