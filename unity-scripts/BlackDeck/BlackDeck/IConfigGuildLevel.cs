using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigGuildLevel
{
	IReadOnlyList<IConfigGuildLevelData> ConfigGuildLevelDatas { get; }

	int GetGuildLevel(int currentExp);

	int GetCurrentLevelExp(int currentLevel);

	bool IsMaxGuildLevel(int currentLevel);

	int GetNextLevelExp(int currentLevel);

	int GetMaxExp();
}
