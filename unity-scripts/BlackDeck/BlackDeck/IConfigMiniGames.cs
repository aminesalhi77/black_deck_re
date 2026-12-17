using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigMiniGames
{
	bool IsActive { get; }

	int WithoutTutorialFingerPuzzleLevel { get; }

	IConfigMiniGame ConfigLoadingMiniGameClassic { get; }

	IConfigMiniGame ConfigLoadingMiniGameMahjong { get; }

	IReadOnlyList<IConfigBattlePuzzle> ConfigBattlePuzzles { get; }
}
