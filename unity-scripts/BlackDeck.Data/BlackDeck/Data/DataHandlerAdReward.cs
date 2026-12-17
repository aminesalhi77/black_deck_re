namespace BlackDeck.Data;

internal class DataHandlerAdReward : DataHandlerBase<DataRequestAdReward, DataResultAdReward>
{
	protected override bool HandleRequest(DataRequestAdReward request, IDataRequestContext context)
	{
		return false;
	}

	private void AddConsecutiveCount(ref DataModelAdRewardsPlaceCategory placeCategory)
	{
	}

	private void AddDayCount(ref DataModelAdRewardsPlaceCategory placeCategory)
	{
	}
}
