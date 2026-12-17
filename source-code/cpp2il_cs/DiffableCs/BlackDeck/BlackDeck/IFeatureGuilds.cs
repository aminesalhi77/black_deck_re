namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureGuilds : IFeature
{

	public event Action<String> OnAnnouncementChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<IDataModelArenaPlayer> OnArenaPlayerChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnFragmentRequestQueueChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<String> OnGuildArenaPlayerLeave
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnGuildBossesChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<NetworkGuildInfo> OnGuildChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnGuildChatClosed
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnGuildChatOpened
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnGuildInfoUpdated
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<NetworkGuildInfo> OnGuildJoin
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnGuildLeave
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<String> OnGuildRemoved
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnGuildWarsChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnJoinLeaveGuild
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<Boolean> OnRoleChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnSearchGuildsChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public int ActiveGuildBansCount
	{
		 get { } //Length: 0
	}

	public int ActiveGuildJoinRequestCount
	{
		 get { } //Length: 0
	}

	public NetworkGuildBosses GuildBosses
	{
		 get { } //Length: 0
	}

	public string GuildId
	{
		 get { } //Length: 0
	}

	[Nullable(2)]
	public NetworkGuildInfo GuildInfo
	{
		[NullableContext(2)]
		 get { } //Length: 0
	}

	public GuildRole GuildRole
	{
		 get { } //Length: 0
	}

	public string GuildShard
	{
		 get { } //Length: 0
	}

	public NetworkGuildWars GuildWars
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<NetworkGuildInfo> SearchGuilds
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnAnnouncementChanged(Action<String> value) { }

	[CompilerGenerated]
	public void add_OnArenaPlayerChanged(Action<IDataModelArenaPlayer> value) { }

	[CompilerGenerated]
	public void add_OnFragmentRequestQueueChanged(Action value) { }

	[CompilerGenerated]
	public void add_OnGuildArenaPlayerLeave(Action<String> value) { }

	[CompilerGenerated]
	public void add_OnGuildBossesChanged(Action value) { }

	[CompilerGenerated]
	public void add_OnGuildChanged(Action<NetworkGuildInfo> value) { }

	[CompilerGenerated]
	public void add_OnGuildChatClosed(Action value) { }

	[CompilerGenerated]
	public void add_OnGuildChatOpened(Action value) { }

	[CompilerGenerated]
	public void add_OnGuildInfoUpdated(Action value) { }

	[CompilerGenerated]
	public void add_OnGuildJoin(Action<NetworkGuildInfo> value) { }

	[CompilerGenerated]
	public void add_OnGuildLeave(Action value) { }

	[CompilerGenerated]
	public void add_OnGuildRemoved(Action<String> value) { }

	[CompilerGenerated]
	public void add_OnGuildWarsChanged(Action value) { }

	[CompilerGenerated]
	public void add_OnJoinLeaveGuild(Action value) { }

	[CompilerGenerated]
	public void add_OnRoleChanged(Action<Boolean> value) { }

	[CompilerGenerated]
	public void add_OnSearchGuildsChanged(Action value) { }

	public UniTask AutoJoin() { }

	public bool CanSendAnnouncement(out TimeSpan o) { }

	public bool CanSendFragmentsHelpRequest() { }

	public bool CheckCreateGuild() { }

	public bool CheckRoleAction(GuildRoleAction roleAction) { }

	public int get_ActiveGuildBansCount() { }

	public int get_ActiveGuildJoinRequestCount() { }

	public NetworkGuildBosses get_GuildBosses() { }

	public string get_GuildId() { }

	[NullableContext(2)]
	public NetworkGuildInfo get_GuildInfo() { }

	public GuildRole get_GuildRole() { }

	public string get_GuildShard() { }

	public NetworkGuildWars get_GuildWars() { }

	public IReadOnlyList<NetworkGuildInfo> get_SearchGuilds() { }

	public int GetAlerts() { }

	public Nullable<Int32> GetCurrentGuildExp() { }

	public TimeSpan GetFragmentsHelpRequestCooldownTime() { }

	public int GetGuildChatAlerts() { }

	public UniTask<NetworkGuildInfo> GetGuildInfo(CancellationToken token) { }

	public Nullable<Int32> GetGuildLevel() { }

	public string GetGuildQuestsResetTimeString() { }

	public string GetGuildShopResetTimeString() { }

	public string GetGuildShopSlotTimerString(IConfigGuildShopSlot slotConfig) { }

	public string GetLegendarySundayLeftTime() { }

	public string GetSearchGuildsNextCursor() { }

	public IReadOnlyList<IDataModelItem> GetShopSlotLootById(string slotId, IGameRandom random = null) { }

	public NetworkUserInfo GetUserInfo(string userId) { }

	[NullableContext(0)]
	public UniTask<Boolean> GuildAnnouncementUpdate(string message, CancellationToken token) { }

	public UniTask<NetworkGuildInfo> GuildAutoJoin(string language, bool guildPopup, CancellationToken token) { }

	public UniTask GuildJoinAccept(string userId, string messageId, CancellationToken token) { }

	public UniTask GuildJoinReject(string userId, string messageId, CancellationToken token) { }

	public UniTask GuildJoinRequest(string guildId, string requestMessage, CancellationToken token) { }

	[NullableContext(0)]
	public UniTask<Boolean> GuildLeave(CancellationToken token) { }

	public UniTask<NetworkUserInfo> GuildNextLeaderInfo(CancellationToken token) { }

	public UniTask GuildRequestFragmentSendHelp(IChatMessageFragmentsRequest message, int count, int chapterIndex, CancellationToken token) { }

	public UniTask GuildRequestFragmentsHelp(int maxFragmentsCount, string cardId, CancellationToken token) { }

	public UniTask GuildRequestFragmentsHelpSpeedUp(string messageId, CancellationToken token) { }

	public UniTask<ValueTuple`2<Boolean, Boolean>> GuildSearch(string nameFilter, Nullable<Boolean> isOpen, string language, CancellationToken token) { }

	public UniTask GuildSearchNext(CancellationToken token) { }

	[NullableContext(0)]
	public UniTask<Boolean> GuildUserDemote(string userId, bool clearMessages, CancellationToken token) { }

	[NullableContext(0)]
	public UniTask<Boolean> GuildUserPromote(string userId, CancellationToken token) { }

	public void InvokeOnGuildChatClosed() { }

	public bool IsGuildShopTimerSlotLocked(IConfigGuildShopSlot slotConfig) { }

	public bool IsHaveGuild() { }

	public bool IsMyGuild(string guildId) { }

	public bool IsNeedShowJoinedPopUp() { }

	public bool IsNeedShowKickedPopUp() { }

	public bool IsNextLeader() { }

	public bool IsQueueGuildRequestFragmentSendHelp(string helpId) { }

	public bool IsRoleChanged(out bool isPromoted) { }

	public bool IsSupportGuilds() { }

	public bool IsUserGuild(NetworkGuildInfo guildInfo, string userId) { }

	public void JoinedPopUpShowed() { }

	public void JoinGuildInfo(NetworkGuildInfo guildInfo) { }

	public void KickedPopUpShowed() { }

	public void OpenChampionInfo(NetworkGuildWarChampion champion, bool attackDeck = false, int deckIndex = -1, bool forceSelectButtonsState = false) { }

	public void OpenGuild(NetworkGuildInfo guildInfo, bool isShowPreloader = false, bool isDisableSendWars = false) { }

	public void OpenGuilds(bool isLoadPanel = false, bool isOpenPopUps = true, Action callBack = null) { }

	public void OpenPlayerInfo(IDataModelArenaPlayer player, NetworkGuildInfo guildInfo, bool attackDeck = false, bool isPlayerInfoUpdated = true, IDataModelArenaLog log = null) { }

	[CompilerGenerated]
	public void remove_OnAnnouncementChanged(Action<String> value) { }

	[CompilerGenerated]
	public void remove_OnArenaPlayerChanged(Action<IDataModelArenaPlayer> value) { }

	[CompilerGenerated]
	public void remove_OnFragmentRequestQueueChanged(Action value) { }

	[CompilerGenerated]
	public void remove_OnGuildArenaPlayerLeave(Action<String> value) { }

	[CompilerGenerated]
	public void remove_OnGuildBossesChanged(Action value) { }

	[CompilerGenerated]
	public void remove_OnGuildChanged(Action<NetworkGuildInfo> value) { }

	[CompilerGenerated]
	public void remove_OnGuildChatClosed(Action value) { }

	[CompilerGenerated]
	public void remove_OnGuildChatOpened(Action value) { }

	[CompilerGenerated]
	public void remove_OnGuildInfoUpdated(Action value) { }

	[CompilerGenerated]
	public void remove_OnGuildJoin(Action<NetworkGuildInfo> value) { }

	[CompilerGenerated]
	public void remove_OnGuildLeave(Action value) { }

	[CompilerGenerated]
	public void remove_OnGuildRemoved(Action<String> value) { }

	[CompilerGenerated]
	public void remove_OnGuildWarsChanged(Action value) { }

	[CompilerGenerated]
	public void remove_OnJoinLeaveGuild(Action value) { }

	[CompilerGenerated]
	public void remove_OnRoleChanged(Action<Boolean> value) { }

	[CompilerGenerated]
	public void remove_OnSearchGuildsChanged(Action value) { }

	[NullableContext(0)]
	public UniTask<Boolean> RequestGuildAddExpAsync(int addExp, SourceData source, CancellationToken token) { }

	public UniTask<IReadOnlyList`1<IDataModelItem>> RequestGuildBuyShopItem(IConfigGuildShopSlot configGuildShopSlot, int buyCount, CancellationToken token) { }

	public UniTask<ValueTuple`2<NetworkGuildInfo, GuildJoinType>> RequestGuildCreate(string name, string description, string avatarUrl, bool isOpen, int minRank, string language, CancellationToken token) { }

	public UniTask<Boolean> RequestGuildEdit(string guildId, string description, string avatarUrl, bool isOpen, int minRank, string language, int maxCount, CancellationToken token) { }

	public void SaveRoleInPlayer() { }

	public void SetActiveGuildBansCount(int activeGuildBansCount) { }

	public void SetActiveGuildJoinRequestCount(int activeGuildJoinRequestCount) { }

	public void SetGuildInfo(NetworkGuildInfo guildInfo, GuildChangeStatsType type = 0) { }

	public void UpdateShopSlotLoot(string slotId, IGameRandom random = null) { }

	public void UpdateUserDamage(GuildBossType bossType, GuildBossDifficulty difficulty, long userDamage, int revision) { }

}

