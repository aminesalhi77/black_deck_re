using System.Collections.Generic;

namespace BlackDeck;

public class RefreshFoundCardsRequest : BaseRequest<RefreshFoundCardsRequest, RefreshFoundCardsRequestResult>
{
	public IReadOnlyList<string> NewCardIds;
}
