namespace BlackDeck.Data;

internal sealed class DataHandlerArenaBattleBegan : DataHandlerBase<DataRequestArenaBattleBegan, DataResultArenaBattleBegan>
{
	protected override bool HandleRequest(DataRequestArenaBattleBegan request, IDataRequestContext context)
	{
		return false;
	}
}
