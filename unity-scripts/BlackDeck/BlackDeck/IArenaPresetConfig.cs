using System.Collections.Generic;

namespace BlackDeck;

public interface IArenaPresetConfig
{
	int PresetBattlesCount { get; }

	IReadOnlyList<string> PresetDecksJson { get; }
}
