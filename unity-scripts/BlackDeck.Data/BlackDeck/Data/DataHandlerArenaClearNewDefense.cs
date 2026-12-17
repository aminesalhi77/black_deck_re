namespace BlackDeck.Data;

internal sealed class DataHandlerArenaClearNewDefense : DataHandlerBase<DataRequestArenaClearNewDefense, DataResultArenaClearNewDefense>
{
	protected override bool HandleRequest(DataRequestArenaClearNewDefense request, IDataRequestContext context)
	{
		return false;
	}
}
