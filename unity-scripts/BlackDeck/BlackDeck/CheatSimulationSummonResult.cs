using System.Collections.Generic;

namespace BlackDeck;

public sealed class CheatSimulationSummonResult : BaseResult
{
	public Dictionary<string, Dictionary<string, int>> SummonResultDict { get; set; }
}
