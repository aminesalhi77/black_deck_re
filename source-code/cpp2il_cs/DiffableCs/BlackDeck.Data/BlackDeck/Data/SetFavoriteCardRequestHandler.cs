namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class SetFavoriteCardRequestHandler : DataHandlerBase<SetFavoriteCardRequest, SetFavoriteCardRequestResult>
{

	public SetFavoriteCardRequestHandler() { }

	private static bool Exists(IDataRequestContext context, string cardId) { }

	protected virtual bool HandleRequest(SetFavoriteCardRequest request, IDataRequestContext context) { }

}

