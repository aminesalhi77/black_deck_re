namespace BlackDeck.Data;

internal class ClaimDailyRewardRequestHandler : DataHandlerBase<ClaimDailyRewardRequest, ClaimDailyRewardResult>
{
	protected override bool HandleRequest(ClaimDailyRewardRequest request, IDataRequestContext context)
	{
		return false;
	}
}
