namespace BlackDeck.Data;

internal sealed class DataHandlerAdRewardBattleRewardSkip : DataHandlerBase<DataRequestAdRewardBattleRewardSkip, DataResultAdRewardBattleRewardSkip>
{
	protected override bool HandleRequest(DataRequestAdRewardBattleRewardSkip request, IDataRequestContext context)
	{
		return false;
	}
}
