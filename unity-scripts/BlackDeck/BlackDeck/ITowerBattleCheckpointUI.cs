using System.Collections.Generic;

namespace BlackDeck;

public interface ITowerBattleCheckpointUI
{
	bool IsOpen { get; }

	void Show(IReadOnlyList<IDeckCard> lootCards);
}
