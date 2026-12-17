using System.Collections.Generic;

namespace BlackDeck.Data;

internal sealed class DataHandlerArenaCheckMailDefense : DataHandlerBase<DataRequestArenaCheckMailDefense, DataResultArenaCheckMailDefense>
{
	protected override bool HandleRequest(DataRequestArenaCheckMailDefense request, IDataRequestContext context)
	{
		return false;
	}

	private bool IsLogContain(List<DataModelArenaLog> logs, DataModelArenaLog log)
	{
		return false;
	}
}
