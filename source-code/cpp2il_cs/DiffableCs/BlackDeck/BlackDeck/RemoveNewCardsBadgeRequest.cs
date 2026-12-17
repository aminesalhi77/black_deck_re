namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public class RemoveNewCardsBadgeRequest : BaseRequest<RemoveNewCardsBadgeRequest, RemoveNewCardsRequestResult>
{
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public IEnumerable<String> CardIds; //Field offset: 0x48

	public RemoveNewCardsBadgeRequest() { }

}

