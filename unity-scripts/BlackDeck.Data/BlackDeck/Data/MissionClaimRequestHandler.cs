using System;
using System.Collections.Generic;

namespace BlackDeck.Data;

internal class MissionClaimRequestHandler : DataHandlerBase<MissionClaimRequest, MissionClaimResult>
{
	private static DataModelMission GetMission(IEnumerable<DataModelMission> missions, string id)
	{
		return null;
	}

	private static IReadOnlyList<DataModelMission> GetMissions(IEnumerable<DataModelMission> missions, Predicate<DataModelMission> predicate)
	{
		return null;
	}

	private static bool IsAll(IEnumerable<DataModelMission> missions, Predicate<DataModelMission> predicate)
	{
		return false;
	}

	private void CheckQuests(IDataRequestContext context, MissionClaimRequest request, DataTypes.MissionType missionType, MissionTrigger resultTrigger, MissionTrigger currentMissionTrigger, IGameRandom random, IGameTime time)
	{
	}

	private void CheckGuildQuests(IDataRequestContext context, MissionClaimRequest request, DataTypes.MissionType missionType, MissionTrigger resultTrigger, IGameRandom random, IGameTime time)
	{
	}

	private void CheckChallenges(IDataRequestContext context, MissionClaimRequest request, DataTypes.MissionType missionType, MissionTrigger resultTrigger, MissionTrigger currentMissionTrigger, IGameRandom random, IGameTime time)
	{
	}

	private void CheckMissions(IDataRequestContext context, MissionClaimRequest request, MissionTrigger resultTrigger, MissionTrigger currentMissionTrigger, IGameRandom random, IGameTime time)
	{
	}

	protected override bool HandleRequest(MissionClaimRequest request, IDataRequestContext context)
	{
		return false;
	}
}
