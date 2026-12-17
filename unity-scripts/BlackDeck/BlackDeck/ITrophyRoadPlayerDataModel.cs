using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface ITrophyRoadPlayerDataModel
{
	IDataModelMission GetMissionData(string missionId);

	int GetEventPoints(string trophyRoadId);

	int GetBonusRewardsCount(string trophyRoadId);

	UniTask<DataTrophyRoadUpdateRequest> UpdateRequestAsync(DataTrophyRoadUpdateRequest request);

	UniTask<DataTrophyRoadClaimBonusRequest> ClaimBonusRequestAsync(DataTrophyRoadClaimBonusRequest request);
}
