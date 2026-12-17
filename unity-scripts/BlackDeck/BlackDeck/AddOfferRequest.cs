using Newtonsoft.Json;

namespace BlackDeck;

public class AddOfferRequest : BaseRequest<AddOfferRequest, AddOfferResult>
{
	public string OfferId;

	[JsonConstructor]
	public AddOfferRequest()
	{
	}

	public AddOfferRequest(string offerID)
	{
	}
}
