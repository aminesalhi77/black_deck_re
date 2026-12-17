namespace BlackDeck.Data;

internal sealed class DataHandlerGodsFoundCardChanged : DataHandlerBase<DataRequestGodsFoundCardChanged, DataResultGodsFoundCardChanged>
{
	protected override bool HandleRequest(DataRequestGodsFoundCardChanged request, IDataRequestContext context)
	{
		return false;
	}
}
