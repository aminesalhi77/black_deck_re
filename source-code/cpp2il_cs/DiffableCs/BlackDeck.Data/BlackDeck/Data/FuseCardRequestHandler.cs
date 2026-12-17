namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class FuseCardRequestHandler : DataHandlerBase<FuseCardRequest, FuseCardRequestResult>
{

	public FuseCardRequestHandler() { }

	protected virtual bool HandleRequest(FuseCardRequest request, IDataRequestContext context) { }

}

