namespace BlackDeck;

[NullableContext(1)]
public interface ITrophyRoadPlayerDataModel
{

	public UniTask<DataTrophyRoadClaimBonusRequest> ClaimBonusRequestAsync(DataTrophyRoadClaimBonusRequest request) { }

	public int GetBonusRewardsCount(string trophyRoadId) { }

	public int GetEventPoints(string trophyRoadId) { }

	public IDataModelMission GetMissionData(string missionId) { }

	public UniTask<DataTrophyRoadUpdateRequest> UpdateRequestAsync(DataTrophyRoadUpdateRequest request) { }

}

