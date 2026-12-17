namespace BlackDeck.Data;

internal class FuseRefreshRequestHandler : DataHandlerBase<FuseRefreshRequest, FuseRefreshResult>
{
	protected override bool HandleRequest(FuseRefreshRequest request, IDataRequestContext context)
	{
		return false;
	}
}
