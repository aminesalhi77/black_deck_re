using System.Collections.Generic;

namespace BlackDeck;

public sealed class CheatSimulationLootGenerateResult : BaseResult
{
	public Dictionary<string, Dictionary<string, int>> ResultDict { get; }
}
