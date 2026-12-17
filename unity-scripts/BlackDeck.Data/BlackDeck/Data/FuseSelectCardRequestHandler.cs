namespace BlackDeck.Data;

internal class FuseSelectCardRequestHandler : DataHandlerBase<FuseSelectCardRequest, SelectCardRequestResult>
{
	protected override bool HandleRequest(FuseSelectCardRequest request, IDataRequestContext context)
	{
		return false;
	}
}
