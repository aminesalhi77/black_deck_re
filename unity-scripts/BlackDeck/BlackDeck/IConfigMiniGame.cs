using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigMiniGame
{
	MiniGameMode Mode { get; }

	bool Closable { get; }

	IConfigCardMiniGame AllyCard { get; }

	IReadOnlyList<IConfigStepMiniGame> Steps { get; }

	IReadOnlyList<IDataLootConfig> Reward { get; }
}
