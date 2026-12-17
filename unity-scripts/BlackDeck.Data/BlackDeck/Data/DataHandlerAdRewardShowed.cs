namespace BlackDeck.Data;

internal class DataHandlerAdRewardShowed : DataHandlerBase<DataRequestAdRewardShowed, DataResultAdRewardShowed>
{
	protected override bool HandleRequest(DataRequestAdRewardShowed request, IDataRequestContext context)
	{
		return false;
	}
}
