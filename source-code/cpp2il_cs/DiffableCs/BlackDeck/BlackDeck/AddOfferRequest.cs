namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class AddOfferRequest : BaseRequest<AddOfferRequest, AddOfferResult>
{
	public string OfferId; //Field offset: 0x48

	[JsonConstructor]
	public AddOfferRequest() { }

	public AddOfferRequest(string offerID) { }

}

