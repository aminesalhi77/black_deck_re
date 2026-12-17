namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class SetFavoriteCardRequest : BaseRequest<SetFavoriteCardRequest, SetFavoriteCardRequestResult>
{
	public string CardId; //Field offset: 0x48

	[JsonConstructor]
	public SetFavoriteCardRequest() { }

	public SetFavoriteCardRequest(string cardId) { }

}

