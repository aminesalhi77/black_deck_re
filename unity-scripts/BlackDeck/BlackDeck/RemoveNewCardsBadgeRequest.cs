using System.Collections.Generic;

namespace BlackDeck;

public class RemoveNewCardsBadgeRequest : BaseRequest<RemoveNewCardsBadgeRequest, RemoveNewCardsRequestResult>
{
	public IEnumerable<string>? CardIds;
}
