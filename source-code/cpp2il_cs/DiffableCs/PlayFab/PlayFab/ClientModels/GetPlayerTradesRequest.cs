namespace PlayFab.ClientModels;

public class GetPlayerTradesRequest : PlayFabRequestCommon
{
	public Nullable<TradeStatus> StatusFilter; //Field offset: 0x18

	public GetPlayerTradesRequest() { }

}

