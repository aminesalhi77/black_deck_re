namespace PlayFab.ClientModels;

public class GetTradeStatusResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public TradeInfo Trade; //Field offset: 0x20

	public GetTradeStatusResponse() { }

}

