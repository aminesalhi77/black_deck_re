namespace BlackDeck.Data;

internal class ReadLetterRequestHandler : DataHandlerBase<ReadLetterRequest, ReadLetterRequestResult>
{
	protected override bool HandleRequest(ReadLetterRequest request, IDataRequestContext context)
	{
		return false;
	}
}
