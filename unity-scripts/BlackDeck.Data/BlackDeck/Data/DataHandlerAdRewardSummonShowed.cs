namespace BlackDeck.Data;

internal sealed class DataHandlerAdRewardSummonShowed : DataHandlerBase<DataRequestAdRewardSummonShowed, DataResultAdRewardSummonShowed>
{
	protected override bool HandleRequest(DataRequestAdRewardSummonShowed request, IDataRequestContext context)
	{
		return false;
	}
}
