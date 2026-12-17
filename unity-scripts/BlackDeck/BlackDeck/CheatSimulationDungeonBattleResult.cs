using System.Collections.Generic;

namespace BlackDeck;

public sealed class CheatSimulationDungeonBattleResult : BaseResult
{
	public IReadOnlyDictionary<string, int> SimulationResultDict;
}
