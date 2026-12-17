namespace BlackDeck.Data;

internal class UseTemporaryResourceHandler : DataHandlerBase<UseTemporaryResourceRequest, UseTemporaryResourceResult>
{
	protected override bool HandleRequest(UseTemporaryResourceRequest request, IDataRequestContext context)
	{
		return false;
	}
}
