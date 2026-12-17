namespace BlackDeck.Data;

internal class ClaimRewardCardRequestHandler : DataHandlerBase<ClaimRewardCardRequest, ClaimRewardCardRequestResult>
{
	protected override bool HandleRequest(ClaimRewardCardRequest request, IDataRequestContext context)
	{
		return false;
	}
}
