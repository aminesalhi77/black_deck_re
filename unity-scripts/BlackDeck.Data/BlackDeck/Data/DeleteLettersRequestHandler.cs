namespace BlackDeck.Data;

internal class DeleteLettersRequestHandler : DataHandlerBase<DeleteLettersRequest, DeleteLettersRequestResult>
{
	protected override bool HandleRequest(DeleteLettersRequest request, IDataRequestContext context)
	{
		return false;
	}
}
