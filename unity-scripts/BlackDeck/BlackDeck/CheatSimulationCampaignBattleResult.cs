using System.Collections.Generic;

namespace BlackDeck;

public sealed class CheatSimulationCampaignBattleResult : BaseResult
{
	public IReadOnlyDictionary<string, int> SimulationResultDict;
}
