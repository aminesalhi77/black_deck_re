using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureMissions : IFeature
{
	IEnumerable<IDataModelMission> NotClaimedMissions { get; }

	IEnumerable<IDataModelMission> NotCompleteMissions { get; }

	event Action OnMissionsChanged;

	event Action<IConfigMission> OnMissionCompleted;

	void MissionCompleted(IEventBase eventBase);

	UniTask<IReadOnlyList<IDataModelItem>> MissionClaim(DataTypes.MissionType group, string missionId, CancellationToken token, bool isRewardFromAd = false, int coinsFactor = 1);

	UniTask<IReadOnlyList<IDataModelItem>> MissionsClaim(IReadOnlyCollection<IDataModelMission> missions, CancellationToken token, bool isRewardFromAd = false, int coinsFactor = 1);

	UniTask CheatCompleteMission(DataTypes.MissionType group, string missionId, CancellationToken token);

	IEnumerable<IDataModelMission> GetMissions(Func<IDataModelMission, bool> predicate);

	IDataModelMission GetMission(Func<IDataModelMission, bool> predicate);

	void MissionRefresh();

	bool HasUnclaimedMissions(DataTypes.MissionType missionType);

	int GetUnclaimedMissionsCount(DataTypes.MissionType missionType);

	bool IsMissionLock(DataTypes.MissionType type);
}
