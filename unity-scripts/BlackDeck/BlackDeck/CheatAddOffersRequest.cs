using System.Collections.Generic;

namespace BlackDeck;

public sealed class CheatAddOffersRequest : BaseRequest<CheatAddOffersRequest, CheatAddOffersResult>
{
	public List<string> Ids;
}
