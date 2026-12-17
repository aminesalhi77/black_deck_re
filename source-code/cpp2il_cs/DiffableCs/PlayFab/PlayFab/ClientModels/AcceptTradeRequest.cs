namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class AcceptTradeRequest : PlayFabRequestCommon
{
	public List<String> AcceptedInventoryInstanceIds; //Field offset: 0x18
	public string OfferingPlayerId; //Field offset: 0x20
	public string TradeId; //Field offset: 0x28

	public AcceptTradeRequest() { }

}

