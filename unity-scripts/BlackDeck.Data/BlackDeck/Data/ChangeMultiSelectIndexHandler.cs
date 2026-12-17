namespace BlackDeck.Data;

internal class ChangeMultiSelectIndexHandler : DataHandlerBase<ChangeMultiSelectIndexRequest, ChangeMultiSelectIndexRequestResult>
{
	protected override bool HandleRequest(ChangeMultiSelectIndexRequest request, IDataRequestContext context)
	{
		return false;
	}
}
