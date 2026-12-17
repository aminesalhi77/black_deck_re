using System.Collections.Generic;

namespace BlackDeck.Data;

internal class DataHandlerLiveOpsRequest : DataHandlerBase<DataLiveOpsRequest, DataLiveOpsRequestResult>
{
	protected override bool HandleRequest(DataLiveOpsRequest request, IDataRequestContext context)
	{
		return false;
	}

	private int GetRandomPoints(List<int> values, List<int> weights, IGameRandom random)
	{
		return 0;
	}
}
