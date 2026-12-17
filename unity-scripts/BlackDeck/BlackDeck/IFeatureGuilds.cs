using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureGuilds : IFeature
{
	NetworkGuildInfo? GuildInfo { get; }

	NetworkGuildBosses GuildBosses { get; }

	NetworkGuildWars GuildWars { get; }

	string GuildShard { get; }

	string GuildId { get; }

	GuildRole GuildRole { get; }

	int ActiveGuildJoinRequestCount { get; }

	int ActiveGuildBansCount { get; }

	IReadOnlyList<NetworkGuildInfo> SearchGuilds { get; }

	event Action<NetworkGuildInfo> OnGuildChanged;

	event Action<IDataModelArenaPlayer> OnArenaPlayerChanged;

	event Action OnJoinLeaveGuild;

	event Action<string> OnGuildRemoved;

	event Action<NetworkGuildInfo> OnGuildJoin;

	event Action OnGuildLeave;

	event Action OnSearchGuildsChanged;

	event Action<bool> OnRoleChanged;

	event Action OnGuildChatOpened;

	event Action OnGuildChatClosed;

	event Action<string> OnAnnouncementChanged;

	event Action<string> OnGuildArenaPlayerLeave;

	event Action OnGuildBossesChanged;

	event Action OnGuildInfoUpdated;

	event Action OnGuildWarsChanged;

	event Action OnFragmentRequestQueueChanged;

	void SetGuildInfo(NetworkGuildInfo guildInfo, GuildChangeStatsType type = GuildChangeStatsType.None);

	void JoinGuildInfo(NetworkGuildInfo guildInfo);

	string GetSearchGuildsNextCursor();

	IReadOnlyList<IDataModelItem> GetShopSlotLootById(string slotId, IGameRandom random = null);

	void UpdateShopSlotLoot(string slotId, IGameRandom random = null);

	bool IsNextLeader();

	bool IsSupportGuilds();

	UniTask AutoJoin();

	void OpenGuilds(bool isLoadPanel = false, bool isOpenPopUps = true, Action callBack = null);

	void OpenGuild(NetworkGuildInfo guildInfo, bool isShowPreloader = false, bool isDisableSendWars = false);

	void OpenPlayerInfo(IDataModelArenaPlayer player, NetworkGuildInfo guildInfo, bool attackDeck = false, bool isPlayerInfoUpdated = true, IDataModelArenaLog? log = null);

	void OpenChampionInfo(NetworkGuildWarChampion champion, bool attackDeck = false, int deckIndex = -1, bool forceSelectButtonsState = false);

	UniTask<(bool, bool)> GuildSearch(string nameFilter, bool? isOpen, string language, CancellationToken token);

	UniTask GuildSearchNext(CancellationToken token);

	UniTask<NetworkGuildInfo> GetGuildInfo(CancellationToken token);

	UniTask<NetworkGuildInfo> GuildAutoJoin(string language, bool guildPopup, CancellationToken token);

	UniTask GuildJoinRequest(string guildId, string requestMessage, CancellationToken token);

	UniTask GuildJoinAccept(string userId, string messageId, CancellationToken token);

	UniTask GuildJoinReject(string userId, string messageId, CancellationToken token);

	UniTask<bool> RequestGuildEdit(string guildId, string description, string avatarUrl, bool isOpen, int minRank, string language, int maxCount, CancellationToken token);

	UniTask<bool> GuildAnnouncementUpdate(string message, CancellationToken token);

	UniTask<bool> GuildUserPromote(string userId, CancellationToken token);

	UniTask<bool> GuildUserDemote(string userId, bool clearMessages, CancellationToken token);

	UniTask<bool> GuildLeave(CancellationToken token);

	UniTask<NetworkUserInfo> GuildNextLeaderInfo(CancellationToken token);

	UniTask GuildRequestFragmentsHelp(int maxFragmentsCount, string cardId, CancellationToken token);

	UniTask GuildRequestFragmentSendHelp(IChatMessageFragmentsRequest message, int count, int chapterIndex, CancellationToken token);

	bool IsQueueGuildRequestFragmentSendHelp(string helpId);

	UniTask GuildRequestFragmentsHelpSpeedUp(string messageId, CancellationToken token);

	UniTask<(NetworkGuildInfo, GuildJoinType)> RequestGuildCreate(string name, string description, string avatarUrl, bool isOpen, int minRank, string language, CancellationToken token);

	bool CheckCreateGuild();

	bool IsHaveGuild();

	bool IsMyGuild(string guildId);

	bool IsUserGuild(NetworkGuildInfo guildInfo, string userId);

	bool CheckRoleAction(ConfigEnums.GuildRoleAction roleAction);

	NetworkUserInfo GetUserInfo(string userId);

	TimeSpan GetFragmentsHelpRequestCooldownTime();

	string GetLegendarySundayLeftTime();

	bool CanSendAnnouncement(out TimeSpan o);

	bool CanSendFragmentsHelpRequest();

	int GetAlerts();

	int GetGuildChatAlerts();

	int? GetGuildLevel();

	int? GetCurrentGuildExp();

	void SetActiveGuildJoinRequestCount(int activeGuildJoinRequestCount);

	void SetActiveGuildBansCount(int activeGuildBansCount);

	bool IsRoleChanged(out bool isPromoted);

	void SaveRoleInPlayer();

	bool IsNeedShowJoinedPopUp();

	bool IsNeedShowKickedPopUp();

	void JoinedPopUpShowed();

	void KickedPopUpShowed();

	void InvokeOnGuildChatClosed();

	UniTask<IReadOnlyList<IDataModelItem>> RequestGuildBuyShopItem(IConfigGuildShopSlot configGuildShopSlot, int buyCount, CancellationToken token);

	bool IsGuildShopTimerSlotLocked(IConfigGuildShopSlot slotConfig);

	string GetGuildShopSlotTimerString(IConfigGuildShopSlot slotConfig);

	string GetGuildShopResetTimeString();

	string GetGuildQuestsResetTimeString();

	UniTask<bool> RequestGuildAddExpAsync(int addExp, SourceData source, CancellationToken token);

	void UpdateUserDamage(ConfigEnums.GuildBossType bossType, ConfigEnums.GuildBossDifficulty difficulty, long userDamage, int revision);
}
