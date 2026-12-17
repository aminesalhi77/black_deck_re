namespace PlayFab.ClientModels;

public class CancelTradeRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public string TradeId; //Field offset: 0x18

	public CancelTradeRequest() { }

}

