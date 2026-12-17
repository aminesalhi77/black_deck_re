namespace BlackDeck.Data;

internal class CopyDeckHandler : DataHandlerBase<CopyDeckRequest, CopyDeckRequestResult>
{
	protected override bool HandleRequest(CopyDeckRequest request, IDataRequestContext context)
	{
		return false;
	}
}
