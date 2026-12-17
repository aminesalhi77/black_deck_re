using System.Collections.Generic;

namespace BlackDeck.Data;

internal class MissionCheatCompleteRequestHandler : DataHandlerBase<MissionCheatCompleteRequest, MissionCheatCompleteResult>
{
	private static DataModelMission GetMission(IEnumerable<DataModelMission> missions, string id)
	{
		return null;
	}

	protected override bool HandleRequest(MissionCheatCompleteRequest request, IDataRequestContext context)
	{
		return false;
	}
}
