namespace BlackDeck.Data;

internal class ClaimActivityRewardRequestHandler : DataHandlerBase<ClaimActivityRewardRequest, ClaimActivityRewardResult>
{
	protected override bool HandleRequest(ClaimActivityRewardRequest request, IDataRequestContext context)
	{
		return false;
	}
}
