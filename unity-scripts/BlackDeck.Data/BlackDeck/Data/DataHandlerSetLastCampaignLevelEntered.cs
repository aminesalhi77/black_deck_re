namespace BlackDeck.Data;

internal class DataHandlerSetLastCampaignLevelEntered : DataHandlerBase<DataRequestSetLastCampaignLevelEntered, DataResultSetLastCampaignLevelEntered>
{
	protected override bool HandleRequest(DataRequestSetLastCampaignLevelEntered request, IDataRequestContext context)
	{
		return false;
	}
}
