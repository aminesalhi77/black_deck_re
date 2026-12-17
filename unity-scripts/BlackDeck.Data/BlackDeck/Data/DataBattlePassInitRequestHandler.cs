namespace BlackDeck.Data;

internal class DataBattlePassInitRequestHandler : DataHandlerBase<DataBattlePassInitRequest, DataBattlePassInitRequestResult>
{
	protected override bool HandleRequest(DataBattlePassInitRequest request, IDataRequestContext context)
	{
		return false;
	}
}
