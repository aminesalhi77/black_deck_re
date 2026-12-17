namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GetTradeStatusRequest : PlayFabRequestCommon
{
	public string OfferingPlayerId; //Field offset: 0x18
	public string TradeId; //Field offset: 0x20

	public GetTradeStatusRequest() { }

}

