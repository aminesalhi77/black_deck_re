using System.Collections.Generic;

namespace BlackDeck.Data;

internal sealed class CheatSimulationSummonHandler : DataHandlerBase<CheatSimulationSummonRequest, CheatSimulationSummonResult>
{
	protected override bool HandleRequest(CheatSimulationSummonRequest request, IDataRequestContext context)
	{
		return false;
	}

	private void AddCount(Dictionary<string, int> counters, string key)
	{
	}
}
