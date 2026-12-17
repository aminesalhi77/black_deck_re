namespace BlackDeck.Data;

internal sealed class FuseCardRequestHandler : DataHandlerBase<FuseCardRequest, FuseCardRequestResult>
{
	protected override bool HandleRequest(FuseCardRequest request, IDataRequestContext context)
	{
		return false;
	}
}
