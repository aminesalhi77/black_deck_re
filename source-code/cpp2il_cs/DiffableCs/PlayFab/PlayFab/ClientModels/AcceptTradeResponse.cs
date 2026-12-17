namespace PlayFab.ClientModels;

public class AcceptTradeResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public TradeInfo Trade; //Field offset: 0x20

	public AcceptTradeResponse() { }

}

