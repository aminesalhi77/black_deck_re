namespace BlackDeck.Network;

[Nullable(0)]
[NullableContext(1)]
[UsedImplicitly]
public sealed class NetworkPlayFabApi : NetworkBackendApi
{
	[CompilerGenerated]
	private struct <CheckSession>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetServerTime>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"time", "cheatTimeShift", "isRemote"})]
		public AsyncUniTaskMethodBuilder<ValueTuple`3<DateTime, TimeSpan, Boolean>> <>t__builder; //Field offset: 0x8

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnDestroy>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RefreshSession>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReLoginSession>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UpdateLoadBalancerSession>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(0)]
	private class JsonNetSerializer : ISerializerPlugin, IPlayFabPlugin
	{

		public JsonNetSerializer() { }

		public override T DeserializeObject(string serialized) { }

		public override T DeserializeObject(string serialized, object serializerStrategy) { }

		public override object DeserializeObject(string serialized) { }

		public override string SerializeObject(object obj) { }

		public override string SerializeObject(object obj, object serializerStrategy) { }

	}


	public virtual string Name
	{
		 get { } //Length: 64
	}

	private static string SessionId
	{
		private get { } //Length: 8
	}

	public NetworkPlayFabApi() { }

	public virtual NetworkRequestBase2<TResult> CallBackend(string functionName, NetworkParametersBase parameters, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultCdnConfig> CdnConfigGet(String[] tags, NetworkContext context) { }

	[AsyncStateMachine(typeof(<CheckSession>d__7))]
	public virtual UniTask CheckSession(NetworkContext networkContext, CancellationToken token) { }

	public virtual string get_Name() { }

	private static string get_SessionId() { }

	[AsyncStateMachine(typeof(<GetServerTime>d__11))]
	[NullableContext(0)]
	public virtual UniTask<ValueTuple`3<DateTime, TimeSpan, Boolean>> GetServerTime(NetworkContext networkContext, CancellationToken token) { }

	[AsyncStateMachine(typeof(<OnDestroy>d__6))]
	public virtual UniTaskVoid OnDestroy(NetworkContext networkContext) { }

	public virtual void OnInitialize() { }

	[AsyncStateMachine(typeof(<RefreshSession>d__8))]
	public virtual UniTask RefreshSession(NetworkContext networkContext, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<ReLoginSession>d__9))]
	public virtual UniTask ReLoginSession(NetworkContext networkContext, CancellationToken cancellationToken) { }

	public virtual NetworkRequestBase2<NetworkResultAccountInfo> RequestAccountInfo(NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultEmpty> RequestBackendLink(string id, string token, bool delete, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultConfigsGetStartup> RequestConfigsGetStartup(NetworkParametersBase parameters, LoadBalancerSession loadBalancerSession) { }

	public virtual NetworkRequestBase2<NetworkResultConsumeItem> RequestConsumeItem(string item, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultInventory> RequestInventory(bool isAll, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultEmpty> RequestLanguageChange(string language, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultEmpty> RequestLink(LoginProviderType providerType, string token, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultLogin> RequestLogin(LoginProviderType type, string token, bool createAccount, LoadBalancerSession loadBalancerSession) { }

	public virtual NetworkRequestBase2<NetworkResultEmpty> RequestNotificationPushSend(string targetUser, string pushType, bool withDelay, bool doChecks, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultEmpty> RequestNotificationSettings(bool isNotificationEnable, int timezoneMinutes, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultEmpty> RequestNotificationSettingsChange(bool disableNotifications, int timeZoneShiftMinutes, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultEmpty> RequestNotificationTokenUpdate(string token, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultOfferwallGet> RequestOfferwallGet(NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultOfferwallLoot> RequestOfferwallLoot(NetworkParametersOfferwallLoot parameters, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultEmpty> RequestProfileDelete(NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultEmpty> RequestRegisterRemoteNotification(string token, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultSubscriptions> RequestSubscriptions(NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultEmpty> RequestUnlink(LoginProviderType providerType, string token, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultEmpty> RequestUpdateAvatar(string url, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultEmpty> RequestUpdateTitleDisplayName(string name, NetworkContext context) { }

	public virtual NetworkRequestBase2<NetworkResultInventory> RequestValidatePurchase(IapTransaction transaction, IReadOnlyList<IDataModelItem> loot, float price, bool isSubscription, string packId, string offerId, bool isTestPurchase, NetworkContext context) { }

	public virtual void Setup() { }

	[AsyncStateMachine(typeof(<UpdateLoadBalancerSession>d__10))]
	public virtual UniTask UpdateLoadBalancerSession(NetworkContext networkContext, CancellationToken cancellationToken) { }

}

