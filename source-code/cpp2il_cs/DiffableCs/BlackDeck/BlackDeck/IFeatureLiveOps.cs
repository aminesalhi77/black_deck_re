namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureLiveOps : IFeature
{

	public event Action OnLiveOpsRefresh
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<String> OnLiveOpsStatusChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public bool IsLocked
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, List`1<IDataModelMission>> LiveOpsMissions
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnLiveOpsRefresh(Action value) { }

	[CompilerGenerated]
	public void add_OnLiveOpsStatusChanged(Action<String> value) { }

	public UniTask CheckToClaimSummonGuaranteedCard(CancellationToken token) { }

	public void DisableAnnouncedAlert(string eventId) { }

	public void DisableNewAlert(string eventId) { }

	public UniTask EndedPopUpClaimRewards(string id, CancellationToken token) { }

	public UniTask EndedPopUpEmptyRewards(string id, CancellationToken token) { }

	public bool get_IsLocked() { }

	public IReadOnlyDictionary<String, List`1<IDataModelMission>> get_LiveOpsMissions() { }

	public IConfigLiveOpsEvent GetActiveBattlePassEvent() { }

	[NullableContext(2)]
	public IConfigLiveOpsEvent GetActiveLiveOpsEventByType(LiveOpsEventType eventType) { }

	public IEnumerable<IConfigLiveOpsEvent> GetActiveLiveOpsEventsByType(LiveOpsEventType eventType) { }

	public string GetActiveSummonLiveOps(string summonType, LiveOpsEventType type) { }

	public int GetAlertCount() { }

	public ValueTuple<LiveOpsEventType, String> GetAlertStatus(string summonType) { }

	public IReadOnlyList<IDataModelItem> GetAllRewards(string id) { }

	public string GetAnnouncementTime(string id) { }

	public int GetEventAlertCount(string eventId) { }

	public IConfigLiveOpsEvent GetEventConfig(string eventId) { }

	[NullableContext(2)]
	public DateTime GetEventEndTime(IConfigLiveOpsEvent eventConfig) { }

	public DateTime GetEventEndTime(string eventId) { }

	public IConfigLiveOpsGroup GetEventGroup(string eventId) { }

	public string GetEventIconName() { }

	public int GetGroupAlertCount(string groupId) { }

	public string GetLastTime(string id) { }

	public IReadOnlyList<ILiveOpsEntity> GetLeaderboardEntries(string liveOpsId) { }

	public IConfigLiveOpsLeaderboard GetLeaderboardLoot(IReadOnlyList<IConfigLiveOpsLeaderboard> liveOpsLeaderboardsConfig, int position) { }

	public int GetLeaderboardPosition(string id) { }

	public string GetListSpriteName(string id) { }

	public string GetLiveOpsAnnouncementTitle(string id) { }

	public string GetLiveOpsDescription(string id) { }

	public IEnumerable<IConfigLiveOpsEvent> GetLiveOpsEventsByCondition(Func<IConfigLiveOpsEvent, Boolean> condition) { }

	public LiveOpsEventType GetLiveOpsEventType(string id) { }

	public IReadOnlyList<IConfigLiveOpsGroup> GetLiveOpsGroups() { }

	[NullableContext(2)]
	public IReadOnlyList<String> GetLiveOpsIdsByGroupId(string groupId) { }

	public string GetLiveOpsLabel1(string id) { }

	public string GetLiveOpsLabel2(string id) { }

	public int GetLiveOpsLeaderboardGroup(string id) { }

	public LiveOpsLockStatus GetLiveOpsLockStatus(string id) { }

	public IReadOnlyList<IDataModelMission> GetLiveOpsMissionsByType(string id, MissionType missionType) { }

	public LiveOpsStatus GetLiveOpsStatus(string id) { }

	public string GetLocalizationKey(string id) { }

	public ValueTuple<LiveOpsEventType, String> GetMainMenuSummonAlertStatus() { }

	public int GetPoints(string eventId) { }

	public string GetPopupSpriteName(string id) { }

	public string GetPostLeaderboardTime(string id) { }

	public IDataModelItem GetReward(string eventId) { }

	public ILiveOpsEntity GetSelfLeaderboardEntry(string id) { }

	public IConfigLiveOpsEvent GetShopEventConfig(IConfigLiveOpsEvent eventConfig) { }

	public void GoToEvent(string id) { }

	public bool IsAvailableEvent(string eventId) { }

	public bool IsEventActiveAndAvailable(string eventId) { }

	[NullableContext(2)]
	public bool IsEventGroupActiveAndUnlocked(IConfigLiveOpsGroup group) { }

	[NullableContext(2)]
	public bool IsEventGroupActiveAndUnlocked(string groupId) { }

	public bool IsGodsEvent(string id) { }

	public bool NeedSyncDataFrequently() { }

	public void OpenLiveOpsShop(IConfigLiveOpsEvent eventConfig) { }

	public void OpenStartedPopUp(string id, bool iiShowedCheaterDetected) { }

	[CompilerGenerated]
	public void remove_OnLiveOpsRefresh(Action value) { }

	[CompilerGenerated]
	public void remove_OnLiveOpsStatusChanged(Action<String> value) { }

	public void StartedPopUpShowed(string id) { }

	public bool TryGetLiveOpsCurrency(string groupId, out ResourceType currencyId) { }

	[NullableContext(0)]
	public UniTask<Boolean> TryUpdateLeaderboard(string liveOpsId, bool isLocalBoard, CancellationToken token) { }

	[NullableContext(0)]
	public UniTask<Boolean> UpdateLeaderboard(string liveOpsId, bool isLocalBoard, CancellationToken token, bool wasEnded = false) { }

}

