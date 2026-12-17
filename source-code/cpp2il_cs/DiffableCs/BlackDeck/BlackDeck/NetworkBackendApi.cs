namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public abstract class NetworkBackendApi
{
	[CompilerGenerated]
	private bool <IsUpdateLoadBalancerSessionInProgress>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private INetworkRealtimeSubsystem <RealtimeSubsystem>k__BackingField; //Field offset: 0x18
	private List<String> NonRetryRequests; //Field offset: 0x20

	public bool IsUpdateLoadBalancerSessionInProgress
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public abstract string Name
	{
		 get { } //Length: 0
	}

	public INetworkRealtimeSubsystem RealtimeSubsystem
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string RpcArenaBattleBegan
	{
		 get { } //Length: 64
	}

	public string RpcArenaInfo
	{
		 get { } //Length: 64
	}

	public string RpcArenaRefresh
	{
		 get { } //Length: 64
	}

	public string RpcConfigsGetStartup
	{
		 get { } //Length: 64
	}

	public string RpcGuildWarBattleComplete
	{
		 get { } //Length: 64
	}

	public string RpcGuildWarGodBattleComplete
	{
		 get { } //Length: 64
	}

	public string RpcLiveOpsRequest
	{
		 get { } //Length: 64
	}

	public string RpcLogAuth
	{
		 get { } //Length: 64
	}

	public string RpcOfferwallGet
	{
		 get { } //Length: 64
	}

	public string RpcProfileCheck
	{
		 get { } //Length: 64
	}

	public string RpcProfileGet
	{
		 get { } //Length: 64
	}

	public string RpcProfileSync
	{
		 get { } //Length: 64
	}

	protected NetworkBackendApi() { }

	public abstract NetworkRequestBase2<TResult> CallBackend(string functionName, NetworkParametersBase parameters, NetworkContext context) { }

	public bool CanRequestBeSkipped(string url) { }

	public abstract NetworkRequestBase2<NetworkResultCdnConfig> CdnConfigGet(String[] tags, NetworkContext context) { }

	public abstract UniTask CheckSession(NetworkContext networkContext, CancellationToken token) { }

	[CompilerGenerated]
	public bool get_IsUpdateLoadBalancerSessionInProgress() { }

	public abstract string get_Name() { }

	[CompilerGenerated]
	public INetworkRealtimeSubsystem get_RealtimeSubsystem() { }

	public string get_RpcArenaBattleBegan() { }

	public string get_RpcArenaInfo() { }

	public string get_RpcArenaRefresh() { }

	public string get_RpcConfigsGetStartup() { }

	public string get_RpcGuildWarBattleComplete() { }

	public string get_RpcGuildWarGodBattleComplete() { }

	public string get_RpcLiveOpsRequest() { }

	public string get_RpcLogAuth() { }

	public string get_RpcOfferwallGet() { }

	public string get_RpcProfileCheck() { }

	public string get_RpcProfileGet() { }

	public string get_RpcProfileSync() { }

	public int GetRequestSize(TParams parameters) { }

	[NullableContext(0)]
	public abstract UniTask<ValueTuple`3<DateTime, TimeSpan, Boolean>> GetServerTime(NetworkContext networkContext, CancellationToken token) { }

	public abstract UniTaskVoid OnDestroy(NetworkContext networkContext) { }

	public override void OnInitialize() { }

	public abstract UniTask RefreshSession(NetworkContext networkContext, CancellationToken cancellationToken) { }

	public abstract UniTask ReLoginSession(NetworkContext networkContext, CancellationToken cancellationToken) { }

	public abstract NetworkRequestBase2<NetworkResultAccountInfo> RequestAccountInfo(NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultEmpty> RequestArenaBattleBegan(IDataModelArenaPlayer player, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultArenaInfo> RequestArenaInfo(IReadOnlyList<String> playersIds, IReadOnlyList<Boolean> excludeCardsAttack, IReadOnlyList<Boolean> excludeCardsDefend, bool isGuildInfo, List<String> decks, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultArenaRefresh> RequestArenaRefresh(NetworkParametersArenaRefresh parameters, NetworkContext context) { }

	public abstract NetworkRequestBase2<NetworkResultEmpty> RequestBackendLink(string id, string token, bool delete, NetworkContext context) { }

	public abstract NetworkRequestBase2<NetworkResultConfigsGetStartup> RequestConfigsGetStartup(NetworkParametersBase parameters, LoadBalancerSession loadBalancerSession) { }

	public abstract NetworkRequestBase2<NetworkResultConsumeItem> RequestConsumeItem(string item, NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultDecksGet> RequestDecksGet(IReadOnlyList<String> decks, NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultEmpty> RequestDecksSync(IReadOnlyList<NetworkPlayerDeck> decks, NetworkContext context) { }

	public abstract NetworkRequestBase2<NetworkResultInventory> RequestInventory(bool isAll, NetworkContext context) { }

	public abstract NetworkRequestBase2<NetworkResultEmpty> RequestLanguageChange(string language, NetworkContext context) { }

	public abstract NetworkRequestBase2<NetworkResultEmpty> RequestLink(LoginProviderType providerType, string token, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultLiveOps> RequestLiveOps(IReadOnlyList<String> liveOpsIds, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultEmpty> RequestLogAuth(LoginProviderType type, string token, string accountFrom, string accountTo, NetworkContext context) { }

	public abstract NetworkRequestBase2<NetworkResultLogin> RequestLogin(LoginProviderType type, string token, bool createAccount, LoadBalancerSession loadBalancerSession) { }

	public abstract NetworkRequestBase2<NetworkResultEmpty> RequestNotificationPushSend(string targetUser, string pushType, bool withDelay, bool doChecks, NetworkContext context) { }

	public abstract NetworkRequestBase2<NetworkResultEmpty> RequestNotificationSettings(bool isNotificationEnable, int timezoneMinutes, NetworkContext context) { }

	public abstract NetworkRequestBase2<NetworkResultEmpty> RequestNotificationSettingsChange(bool disableNotifications, int timeZoneShiftMinutes, NetworkContext context) { }

	public abstract NetworkRequestBase2<NetworkResultEmpty> RequestNotificationTokenUpdate(string token, NetworkContext context) { }

	public abstract NetworkRequestBase2<NetworkResultOfferwallGet> RequestOfferwallGet(NetworkContext context) { }

	public abstract NetworkRequestBase2<NetworkResultOfferwallLoot> RequestOfferwallLoot(NetworkParametersOfferwallLoot parameters, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultProfileCheck> RequestProfileCheck(string bundleName, IReadOnlyDictionary<String, UInt64> revisions, NetworkContext context) { }

	public abstract NetworkRequestBase2<NetworkResultEmpty> RequestProfileDelete(NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultProfileGet> RequestProfileGet(string place, IReadOnlyDictionary<String, Boolean> sentData, IReadOnlyDictionary<String, String> localData, bool isCompressed, NetworkContext context) { }

	public override NetworkRequestBase2<NetworkResultProfileSync> RequestProfileSync(NetworkParametersProfileSync parameters, NetworkContext context, string version = null) { }

	public abstract NetworkRequestBase2<NetworkResultEmpty> RequestRegisterRemoteNotification(string token, NetworkContext context) { }

	public abstract NetworkRequestBase2<NetworkResultSubscriptions> RequestSubscriptions(NetworkContext context) { }

	public abstract NetworkRequestBase2<NetworkResultEmpty> RequestUnlink(LoginProviderType providerType, string token, NetworkContext context) { }

	public abstract NetworkRequestBase2<NetworkResultEmpty> RequestUpdateAvatar(string url, NetworkContext context) { }

	public abstract NetworkRequestBase2<NetworkResultEmpty> RequestUpdateTitleDisplayName(string name, NetworkContext context) { }

	public abstract NetworkRequestBase2<NetworkResultInventory> RequestValidatePurchase(IapTransaction transaction, IReadOnlyList<IDataModelItem> loot, float price, bool isSubscription, string packId, string offerId, bool isTestPurchase, NetworkContext context) { }

	[CompilerGenerated]
	protected void set_IsUpdateLoadBalancerSessionInProgress(bool value) { }

	[CompilerGenerated]
	protected void set_RealtimeSubsystem(INetworkRealtimeSubsystem value) { }

	public override void SetContext(NetworkContext context) { }

	public override void Setup() { }

	public abstract UniTask UpdateLoadBalancerSession(NetworkContext networkContext, CancellationToken cancellationToken) { }

}

