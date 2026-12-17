namespace BlackDeck.Network;

[Nullable(0)]
[NullableContext(1)]
[UsedImplicitly]
public sealed class NetworkNakamaApi : NetworkBackendApi, INetworkBackendMailApi, INetworkBackendGuildsApi
{
	[CompilerGenerated]
	private struct <CheckSession>d__36 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NetworkContext networkContext; //Field offset: 0x18
		[Nullable(0)]
		public NetworkNakamaApi <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private NetworkNakamaContext <nakamaContext>5__2; //Field offset: 0x30
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"time", "cheatTimeShift", "isRemote"})]
		private ValueTuple<DateTime, TimeSpan, Boolean> <serverTime>5__3; //Field offset: 0x38
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"time", "cheatTimeShift", "isRemote"})]
		private Awaiter<ValueTuple<DateTime, TimeSpan, Boolean>> <>u__1; //Field offset: 0x50
		private Awaiter <>u__2; //Field offset: 0x78

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetServerTime>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"time", "cheatTimeShift", "isRemote"})]
		public AsyncUniTaskMethodBuilder<ValueTuple`3<DateTime, TimeSpan, Boolean>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NetworkNakamaApi <>4__this; //Field offset: 0x30
		[Nullable(0)]
		public NetworkContext networkContext; //Field offset: 0x38
		public CancellationToken token; //Field offset: 0x40
		private DateTime <time>5__2; //Field offset: 0x48
		[Nullable(0)]
		private UnityWebRequest <request>5__3; //Field offset: 0x50
		private Awaiter <>u__1; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnDestroy>d__34 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NetworkContext networkContext; //Field offset: 0x10
		[Nullable(0)]
		public NetworkNakamaApi <>4__this; //Field offset: 0x18
		[Nullable(0)]
		private NetworkNakamaContext <nakamaContext>5__2; //Field offset: 0x20
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"time", "cheatTimeShift", "isRemote"})]
		private Awaiter<ValueTuple<DateTime, TimeSpan, Boolean>> <>u__1; //Field offset: 0x28
		private TaskAwaiter <>u__2; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RefreshSession>d__39 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NetworkContext networkContext; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		[Nullable(0)]
		public NetworkNakamaApi <>4__this; //Field offset: 0x28
		[Nullable(0)]
		private NetworkNakamaContext <nakamaContext>5__2; //Field offset: 0x30
		private bool <needRelogin>5__3; //Field offset: 0x38
		[Nullable(0)]
		private TaskAwaiter<ISession> <>u__1; //Field offset: 0x40
		private Awaiter <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendWebRequest>d__74 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public UnityWebRequest webRequest; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<UnityWebRequest> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SessionReLogin>d__35 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NetworkNakamaContext nakamaContext; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		[Nullable(0)]
		private TaskAwaiter<ISession> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UpdateLoadBalancerSession>d__38 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NetworkContext networkContext; //Field offset: 0x18
		[Nullable(0)]
		public NetworkNakamaApi <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(0)]
	private class NotificationPushParams : NetworkParametersBase
	{
		[JsonProperty("TargetUser")]
		public string targetUser; //Field offset: 0x88
		[JsonProperty("PushType")]
		public string pushType; //Field offset: 0x90
		[JsonProperty("DoChecks")]
		public bool doChecks; //Field offset: 0x98
		[JsonProperty("WithDelay")]
		public bool withDelay; //Field offset: 0x99

		public NotificationPushParams() { }

	}

	[NullableContext(0)]
	private class NotificationSettingsParams : NetworkParametersBase
	{
		[JsonProperty("DisableNotifications")]
		public bool disableNotifications; //Field offset: 0x88
		[JsonProperty("TimeZoneShiftMinutes")]
		public int timeZoneShiftMinutes; //Field offset: 0x8C

		public NotificationSettingsParams() { }

	}

	[NullableContext(0)]
	private class NotificationTokenParams : NetworkParametersBase
	{
		[JsonProperty("Token")]
		[Nullable(1)]
		public string token; //Field offset: 0x88

		public NotificationTokenParams() { }

	}

	private static string _guid; //Field offset: 0x0
	private TimeSpan _delta; //Field offset: 0x28
	private float _realtimePreviousRequest; //Field offset: 0x30

	public virtual string Name
	{
		 get { } //Length: 64
	}

	public static string NetworkSession
	{
		 get { } //Length: 236
	}

	public NetworkNakamaApi() { }

	[CompilerGenerated]
	private bool <UpdateLoadBalancerSession>b__38_0() { }

	public virtual NetworkRequestBase2<TResult> CallBackend(string functionName, NetworkParametersBase parameters, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultCdnConfig> CdnConfigGet(String[] tags, NetworkContext context) { }

	[AsyncStateMachine(typeof(<CheckSession>d__36))]
	public virtual UniTask CheckSession(NetworkContext networkContext, CancellationToken cancellationToken) { }

	private UnityWebRequest CreateTimeRequest(NetworkContext networkContext) { }

	public virtual string get_Name() { }

	public static string get_NetworkSession() { }

	[AsyncStateMachine(typeof(<GetServerTime>d__7))]
	[NullableContext(0)]
	public virtual UniTask<ValueTuple`3<DateTime, TimeSpan, Boolean>> GetServerTime(NetworkContext networkContext, CancellationToken token) { }

	[AsyncStateMachine(typeof(<OnDestroy>d__34))]
	public virtual UniTaskVoid OnDestroy(NetworkContext networkContext) { }

	[AsyncStateMachine(typeof(<RefreshSession>d__39))]
	public virtual UniTask RefreshSession(NetworkContext networkContext, CancellationToken cancellationToken) { }

	public virtual UniTask ReLoginSession(NetworkContext networkContext, CancellationToken cancellationToken) { }

	public virtual NetworkRequestBase2<NetworkResultAccountInfo> RequestAccountInfo(NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultEmpty> RequestBackendLink(string id, string token, bool delete, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultConfigsGetStartup> RequestConfigsGetStartup(NetworkParametersBase parameters, LoadBalancerSession loadBalancerSession) { }

	public virtual NetworkRequestBase2<NetworkResultConsumeItem> RequestConsumeItem(string itemId, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultFragmentsHelp> RequestFragmentsHelp(int maxFragmentsCount, string cardId, string currentMessageId, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultFragmentsSendHelp> RequestFragmentsSendHelp(string targetUser, string messageId, int count, int addExp, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultGetGuildLeaderboard> RequestGetGuildLeaderboard(int week, string guildShard, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultEmpty> RequestGuildAddExp(int addExp, int maxExp, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultEmpty> RequestGuildAnnouncementUpdate(string message, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultGuildAutoJoin> RequestGuildAutoJoin(string language, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultGuildBossAddDamage> RequestGuildBossAddDamage(GuildBossType type, GuildBossDifficulty difficulty, long damage, int maxHp, int revision, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultGuildBossUsersDamage> RequestGuildBossUsersDamage(GuildBossType type, GuildBossDifficulty difficulty, int revision, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultGuildCreate> RequestGuildCreate(string name, string description, string avatarUrl, bool isOpen, int minRank, string language, int maxCount, int shard, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultEmpty> RequestGuildEdit(string name, string description, string avatarUrl, bool isOpen, int minRank, string language, int maxCount, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultGuildInfo> RequestGuildInfo(string guildId, List<NetworkGuildBossRevision> revisions, bool disableSendWars, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultEmpty> RequestGuildJoinAccept(string userId, string messageId, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultEmpty> RequestGuildJoinReject(string userId, string messageId, long banDuration, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultGuildJoin> RequestGuildJoinRequest(string guildId, string requestMessage, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultGuildInfo> RequestGuildLeave(NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultUserInfo> RequestGuildNextLeaderInfo(NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultGuildSearch> RequestGuildSearch(string nameFilter, Nullable<Boolean> isOpen, string language, int limit, string cursor, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultEmpty> RequestGuildUserDemote(string userId, long banDuration, bool clearMessages, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultEmpty> RequestGuildUserPromote(string userId, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultGuildWarBattleResult> RequestGuildWarBattleBegan(string warId, string userIdAttacker, string userIdDefender, string userDeckIdAttacker, string userDeckIdDefender, int userDpAttacker, int userDpDefender, int position, string attackGuildId, int attackCooldown, int battleStartDpDefender, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultGuildWarBattleResult> RequestGuildWarBattleComplete(NetworkGuildWarAction guildWarAction, string defenderDeckId, List<String> defenderKilledCards, int cardsCount, int pointsAll, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultGuildWarBattleEmptyResult> RequestGuildWarBattleEmpty(string warId, List<NetworkGuildWarAction> actions, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultEmpty> RequestGuildWarChampionsUpdate(List<String> userIds, bool autoChampions, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultEmpty> RequestGuildWarChampionUpdatePosition(int deckPosition0, int deckPosition1, int deckPosition2, int deckPositionGod0, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultGuildWarBattleResult> RequestGuildWarGodBattleBegan(string warId, string userIdAttacker, string userIdDefender, string userDeckIdAttacker, string userDeckIdDefender, int userDpAttacker, int userDpDefender, int position, string attackGuildId, int attackCooldown, int battleStartDpDefender, int userAltarHpDefender, int battleStartAltarHpDefender, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultGuildWarGodBattleResult> RequestGuildWarGodBattleComplete(NetworkGuildWarAction guildWarAction, string defenderDeckId, int pointsAll, int altarDamageReceived, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultInventory> RequestInventory(bool isAll, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultJoinChat> RequestJoinChat(string guildId, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultEmpty> RequestLanguageChange(string language, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultEmpty> RequestLink(LoginProviderType type, string token, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultListChannelMessages> RequestListChannelMessages(string channelId, int limit, bool forward, string cursor, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultLogin> RequestLogin(LoginProviderType type, string token, bool createAccount, LoadBalancerSession loadBalancerSession) { }

	public override NetworkRequestBase2<NetworkMailResponse> RequestMailCheck(NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultEmpty> RequestMailDelete(List<String> mailIds, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultEmpty> RequestNotificationPushSend(string targetUser, string pushType, bool withDelay, bool doChecks, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultEmpty> RequestNotificationSettings(bool isNotificationEnable, int timezoneMinutes, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultEmpty> RequestNotificationSettingsChange(bool disableNotifications, int timeZoneShiftMinutes, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultEmpty> RequestNotificationTokenUpdate(string token, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultOfferwallGet> RequestOfferwallGet(NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultOfferwallLoot> RequestOfferwallLoot(NetworkParametersOfferwallLoot parameters, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultEmpty> RequestProfileDelete(NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultEmpty> RequestRegisterRemoteNotification(string token, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultRemoveFragmentsHelp> RequestRemoveFragmentsHelp(string messageId, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultEmpty> RequestSendChatMessage(string message, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultSubscriptions> RequestSubscriptions(NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultEmpty> RequestUnlink(LoginProviderType type, string token, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultEmpty> RequestUpdateAvatar(string url, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultEmpty> RequestUpdateTitleDisplayName(string name, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultInventory> RequestValidatePurchase(IapTransaction transaction, IReadOnlyList<IDataModelItem> loot, float price, bool isSubscription, string packId, string offerId, bool isTestPurchase, NetworkContext context) { }

	[AsyncStateMachine(typeof(<SendWebRequest>d__74))]
	private UniTask SendWebRequest(UnityWebRequest webRequest, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<SessionReLogin>d__35))]
	private UniTask SessionReLogin(NetworkNakamaContext nakamaContext, CancellationToken cancellationToken) { }

	public virtual void SetContext(NetworkContext context) { }

	[AsyncStateMachine(typeof(<UpdateLoadBalancerSession>d__38))]
	public virtual UniTask UpdateLoadBalancerSession(NetworkContext networkContext, CancellationToken cancellationToken) { }

}

