using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigCardMiniGame
{
	string CardImage { get; }

	int CardPower { get; }

	IReadOnlyList<IConfigLootMiniGame> Loots { get; }
}
