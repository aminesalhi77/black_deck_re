namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class FuseRefreshRequestHandler : DataHandlerBase<FuseRefreshRequest, FuseRefreshResult>
{

	public FuseRefreshRequestHandler() { }

	protected virtual bool HandleRequest(FuseRefreshRequest request, IDataRequestContext context) { }

}

