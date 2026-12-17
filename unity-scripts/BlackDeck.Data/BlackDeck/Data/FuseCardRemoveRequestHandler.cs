namespace BlackDeck.Data;

internal class FuseCardRemoveRequestHandler : DataHandlerBase<FuseCardRemoveRequest, FuseCardRemoveRequestResult>
{
	protected override bool HandleRequest(FuseCardRemoveRequest request, IDataRequestContext context)
	{
		return false;
	}
}
