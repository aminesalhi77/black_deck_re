using System;

namespace BlackDeck.Data;

internal class DungeonCheckStateRequestHandler : DataHandlerBase<DungeonsCheckStateRequest, DungeonsCheckStateResult>
{
	protected override bool HandleRequest(DungeonsCheckStateRequest request, IDataRequestContext context)
	{
		return false;
	}

	private static (DateTime, DateTime) GetStartEndTime(IDungeonConfig config, DateTime now)
	{
		return default;
	}

	private static bool UpdateDungeonTimers(string id, IDataRequestContext context, DateTime now)
	{
		return false;
	}
}
