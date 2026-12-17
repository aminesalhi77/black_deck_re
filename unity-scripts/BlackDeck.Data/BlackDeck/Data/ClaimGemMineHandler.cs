using System;

namespace BlackDeck.Data;

internal class ClaimGemMineHandler : DataHandlerBase<ClaimGemMineRequest, ClaimGemMineResult>
{
	protected override bool HandleRequest(ClaimGemMineRequest request, IDataRequestContext context)
	{
		return false;
	}

	private void ResetTimer(IConfig config, DataPlayer playerData, int addResourceCount, TimeSpan passedTime, DateTime timeNow)
	{
	}
}
