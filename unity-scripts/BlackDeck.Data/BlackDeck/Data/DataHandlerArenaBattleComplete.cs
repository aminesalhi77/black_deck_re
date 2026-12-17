namespace BlackDeck.Data;

internal sealed class DataHandlerArenaBattleComplete : DataHandlerBase<DataRequestArenaBattleComplete, DataResultArenaBattleComplete>
{
	protected override bool HandleRequest(DataRequestArenaBattleComplete request, IDataRequestContext context)
	{
		return false;
	}
}
