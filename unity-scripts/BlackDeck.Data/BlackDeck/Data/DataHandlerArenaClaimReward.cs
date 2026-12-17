namespace BlackDeck.Data;

internal sealed class DataHandlerArenaClaimReward : DataHandlerBase<DataRequestArenaClaimReward, DataResultArenaClaimReward>
{
	protected override bool HandleRequest(DataRequestArenaClaimReward request, IDataRequestContext context)
	{
		return false;
	}
}
