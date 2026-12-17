using Newtonsoft.Json;

namespace BlackDeck;

public class RemoveOfferRequest : BaseRequest<RemoveOfferRequest, RemoveOfferResult>
{
	public string OfferId;

	[JsonConstructor]
	public RemoveOfferRequest()
	{
	}

	public RemoveOfferRequest(string offerID)
	{
	}
}
