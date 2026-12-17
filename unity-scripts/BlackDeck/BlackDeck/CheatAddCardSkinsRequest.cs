using System.Collections.Generic;

namespace BlackDeck;

public sealed class CheatAddCardSkinsRequest : BaseRequest<CheatAddCardSkinsRequest, CheatAddCardSkinsRequestResult>
{
	public IReadOnlyList<string> CardSkinsIds { get; }

	public CheatAddCardSkinsRequest(IReadOnlyList<string> cardSkinsIds)
	{
	}
}
