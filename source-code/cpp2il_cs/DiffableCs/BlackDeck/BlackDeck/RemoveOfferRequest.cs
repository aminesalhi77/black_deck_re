namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class RemoveOfferRequest : BaseRequest<RemoveOfferRequest, RemoveOfferResult>
{
	public string OfferId; //Field offset: 0x48

	[JsonConstructor]
	public RemoveOfferRequest() { }

	public RemoveOfferRequest(string offerID) { }

}

