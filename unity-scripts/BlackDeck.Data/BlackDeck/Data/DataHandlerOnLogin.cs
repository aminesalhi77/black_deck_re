namespace BlackDeck.Data;

internal sealed class DataHandlerOnLogin : DataHandlerBase<DataRequestOnLogin, DataResultOnLogin>
{
	protected override bool HandleRequest(DataRequestOnLogin request, IDataRequestContext context)
	{
		return false;
	}
}
