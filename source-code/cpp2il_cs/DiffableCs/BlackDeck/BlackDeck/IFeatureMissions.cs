namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureMissions : IFeature
{

	public event Action<IConfigMission> OnMissionCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnMissionsChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public IEnumerable<IDataModelMission> NotClaimedMissions
	{
		 get { } //Length: 0
	}

	public IEnumerable<IDataModelMission> NotCompleteMissions
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnMissionCompleted(Action<IConfigMission> value) { }

	[CompilerGenerated]
	public void add_OnMissionsChanged(Action value) { }

	public UniTask CheatCompleteMission(MissionType group, string missionId, CancellationToken token) { }

	public IEnumerable<IDataModelMission> get_NotClaimedMissions() { }

	public IEnumerable<IDataModelMission> get_NotCompleteMissions() { }

	public IDataModelMission GetMission(Func<IDataModelMission, Boolean> predicate) { }

	public IEnumerable<IDataModelMission> GetMissions(Func<IDataModelMission, Boolean> predicate) { }

	public int GetUnclaimedMissionsCount(MissionType missionType) { }

	public bool HasUnclaimedMissions(MissionType missionType) { }

	public bool IsMissionLock(MissionType type) { }

	public UniTask<IReadOnlyList`1<IDataModelItem>> MissionClaim(MissionType group, string missionId, CancellationToken token, bool isRewardFromAd = false, int coinsFactor = 1) { }

	public void MissionCompleted(IEventBase eventBase) { }

	public void MissionRefresh() { }

	public UniTask<IReadOnlyList`1<IDataModelItem>> MissionsClaim(IReadOnlyCollection<IDataModelMission> missions, CancellationToken token, bool isRewardFromAd = false, int coinsFactor = 1) { }

	[CompilerGenerated]
	public void remove_OnMissionCompleted(Action<IConfigMission> value) { }

	[CompilerGenerated]
	public void remove_OnMissionsChanged(Action value) { }

}

