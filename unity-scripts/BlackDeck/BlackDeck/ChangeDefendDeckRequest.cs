using System.Collections.Generic;

namespace BlackDeck;

public class ChangeDefendDeckRequest : BaseRequest<ChangeDefendDeckRequest, ChangeDefendDeckRequestResult>
{
	public string? LeaderCardId;

	public IReadOnlyList<string> CardIds;

	public int DeckIndex;
}
