namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class RefreshFoundCardsRequest : BaseRequest<RefreshFoundCardsRequest, RefreshFoundCardsRequestResult>
{
	public IReadOnlyList<String> NewCardIds; //Field offset: 0x48

	public RefreshFoundCardsRequest() { }

}

