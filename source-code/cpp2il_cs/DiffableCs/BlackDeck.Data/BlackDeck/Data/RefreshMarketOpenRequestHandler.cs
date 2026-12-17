namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class RefreshMarketOpenRequestHandler : DataHandlerBase<RefreshMarketOpenRequest, RefreshMarketRequestResult>
{

	public RefreshMarketOpenRequestHandler() { }

	protected virtual bool HandleRequest(RefreshMarketOpenRequest request, IDataRequestContext context) { }

}

