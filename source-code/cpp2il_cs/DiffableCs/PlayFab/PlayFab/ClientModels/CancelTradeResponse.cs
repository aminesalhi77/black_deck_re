namespace PlayFab.ClientModels;

public class CancelTradeResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public TradeInfo Trade; //Field offset: 0x20

	public CancelTradeResponse() { }

}

