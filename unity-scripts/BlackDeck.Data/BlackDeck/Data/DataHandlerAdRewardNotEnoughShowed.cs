namespace BlackDeck.Data;

internal sealed class DataHandlerAdRewardNotEnoughShowed : DataHandlerBase<DataRequestAdRewardNotEnoughShowed, DataResultAdRewardNotEnoughShowed>
{
	protected override bool HandleRequest(DataRequestAdRewardNotEnoughShowed request, IDataRequestContext context)
	{
		return false;
	}
}
