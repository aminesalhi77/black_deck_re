using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureLiveOps : IFeature
{
	bool IsLocked { get; }

	IReadOnlyDictionary<string, List<IDataModelMission>> LiveOpsMissions { get; }

	event Action OnLiveOpsRefresh;

	event Action<string> OnLiveOpsStatusChanged;

	IConfigLiveOpsEvent GetEventConfig(string eventId);

	IConfigLiveOpsGroup GetEventGroup(string eventId);

	IReadOnlyList<string?>? GetLiveOpsIdsByGroupId(string? groupId);

	IConfigLiveOpsEvent? GetActiveLiveOpsEventByType(ConfigEnums.LiveOpsEventType eventType);

	IEnumerable<IConfigLiveOpsEvent> GetActiveLiveOpsEventsByType(ConfigEnums.LiveOpsEventType eventType);

	IEnumerable<IConfigLiveOpsEvent> GetLiveOpsEventsByCondition(Func<IConfigLiveOpsEvent, bool> condition);

	IConfigLiveOpsEvent GetActiveBattlePassEvent();

	bool IsAvailableEvent(string eventId);

	bool IsEventActiveAndAvailable(string eventId);

	bool IsEventGroupActiveAndUnlocked(string? groupId);

	bool IsEventGroupActiveAndUnlocked(IConfigLiveOpsGroup? group);

	LiveOpsStatus GetLiveOpsStatus(string id);

	string GetLastTime(string id);

	DateTime GetEventEndTime(IConfigLiveOpsEvent? eventConfig);

	DateTime GetEventEndTime(string eventId);

	string GetListSpriteName(string id);

	string GetPopupSpriteName(string id);

	string GetLocalizationKey(string id);

	string GetLiveOpsLabel1(string id);

	string GetLiveOpsLabel2(string id);

	string GetLiveOpsDescription(string id);

	string GetLiveOpsAnnouncementTitle(string id);

	ConfigEnums.LiveOpsEventType GetLiveOpsEventType(string id);

	bool IsGodsEvent(string id);

	void StartedPopUpShowed(string id);

	UniTask EndedPopUpClaimRewards(string id, CancellationToken token);

	UniTask EndedPopUpEmptyRewards(string id, CancellationToken token);

	int GetLeaderboardPosition(string id);

	IReadOnlyList<IDataModelItem> GetAllRewards(string id);

	void GoToEvent(string id);

	int GetAlertCount();

	int GetEventAlertCount(string eventId);

	int GetGroupAlertCount(string groupId);

	string GetPostLeaderboardTime(string id);

	string GetAnnouncementTime(string id);

	IReadOnlyList<IDataModelMission> GetLiveOpsMissionsByType(string id, DataTypes.MissionType missionType);

	LiveOpsLockStatus GetLiveOpsLockStatus(string id);

	void DisableNewAlert(string eventId);

	void DisableAnnouncedAlert(string eventId);

	bool NeedSyncDataFrequently();

	IConfigLiveOpsLeaderboard GetLeaderboardLoot(IReadOnlyList<IConfigLiveOpsLeaderboard> liveOpsLeaderboardsConfig, int position);

	string GetActiveSummonLiveOps(string summonType, ConfigEnums.LiveOpsEventType type);

	UniTask CheckToClaimSummonGuaranteedCard(CancellationToken token);

	IDataModelItem GetReward(string eventId);

	int GetPoints(string eventId);

	(ConfigEnums.LiveOpsEventType, string) GetMainMenuSummonAlertStatus();

	(ConfigEnums.LiveOpsEventType, string) GetAlertStatus(string summonType);

	UniTask<bool> TryUpdateLeaderboard(string liveOpsId, bool isLocalBoard, CancellationToken token);

	UniTask<bool> UpdateLeaderboard(string liveOpsId, bool isLocalBoard, CancellationToken token, bool wasEnded = false);

	IReadOnlyList<ILiveOpsEntity> GetLeaderboardEntries(string liveOpsId);

	ILiveOpsEntity GetSelfLeaderboardEntry(string id);

	int GetLiveOpsLeaderboardGroup(string id);

	void OpenStartedPopUp(string id, bool iiShowedCheaterDetected);

	bool TryGetLiveOpsCurrency(string groupId, out ConfigEnums.ResourceType currencyId);

	void OpenLiveOpsShop(IConfigLiveOpsEvent eventConfig);

	IConfigLiveOpsEvent GetShopEventConfig(IConfigLiveOpsEvent eventConfig);

	IReadOnlyList<IConfigLiveOpsGroup> GetLiveOpsGroups();

	string GetEventIconName();
}
