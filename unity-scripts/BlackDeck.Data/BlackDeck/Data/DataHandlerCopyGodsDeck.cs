namespace BlackDeck.Data;

internal class DataHandlerCopyGodsDeck : DataHandlerBase<DataRequestCopyGodsDeck, DataResultCopyGodsDeck>
{
	protected override bool HandleRequest(DataRequestCopyGodsDeck request, IDataRequestContext context)
	{
		return false;
	}
}
