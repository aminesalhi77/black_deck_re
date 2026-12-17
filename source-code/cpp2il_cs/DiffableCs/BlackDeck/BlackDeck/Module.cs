namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class Module : MonoBehaviour, IModule
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Version, VersionConfig> <>9__101_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Comparison<VersionConfig> <>9__107_0; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Comparison<IModule> <>9__169_1; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Comparison<IModule> <>9__170_1; //Field offset: 0x20
		[Nullable(0)]
		public static Func<Boolean> <>9__197_0; //Field offset: 0x28
		[Nullable(0)]
		public static Action <>9__197_1; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal VersionConfig <get_Versions>b__101_0(Version x) { }

		internal bool <InitRemoteConfig>b__197_0() { }

		internal void <InitRemoteConfig>b__197_1() { }

		internal int <ModuleRegister>b__169_1(IModule module0, IModule module1) { }

		internal int <ModuleUnregister>b__170_1(IModule module0, IModule module1) { }

		internal int <SetVersions>b__107_0(VersionConfig x, VersionConfig y) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass107_0
	{
		[Nullable(0)]
		public Version localVersion; //Field offset: 0x10

		public <>c__DisplayClass107_0() { }

		[NullableContext(0)]
		internal bool <SetVersions>b__1(VersionConfig x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass168_0
	{
		[Nullable(0)]
		public IFeatureLoading featureLoading; //Field offset: 0x10

		public <>c__DisplayClass168_0() { }

		internal bool <ObserveLoadingComplete>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass169_0
	{
		[Nullable(0)]
		public IModule module; //Field offset: 0x10

		public <>c__DisplayClass169_0() { }

		internal bool <ModuleRegister>b__0(IModule item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass170_0
	{
		[Nullable(0)]
		public IModule module; //Field offset: 0x10

		public <>c__DisplayClass170_0() { }

		internal bool <ModuleUnregister>b__0(IModule item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass171_0
	{
		[Nullable(0)]
		public Type checkType; //Field offset: 0x10

		public <>c__DisplayClass171_0() { }

		internal bool <CreateModules>b__0(IModule item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass193_0
	{
		public bool waitForConfig; //Field offset: 0x10

		public <>c__DisplayClass193_0() { }

		internal void <RemoteConfigUpdate>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass194_0
	{
		public bool waitForConfig; //Field offset: 0x10

		public <>c__DisplayClass194_0() { }

		internal void <RemoteConfigMigrate>b__0() { }

	}

	[CompilerGenerated]
	private struct <Initialize>d__138 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Module <>4__this; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <InitRemoteConfig>d__197 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		private SayKitRemoteConfig <configPrevious>5__2; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<SayKitRemoteConfig> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <InitRemoteConfigCached>d__196 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<SayKitRemoteConfig> <>u__1; //Field offset: 0x20
		private Awaiter <>u__2; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <MigrateRemoteConfig>d__195 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string sourceVersion; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<SayKitRemoteConfig> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ObserveLoadingComplete>d__168 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		private Awaiter <>u__1; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnApplicationStateChanged>d__162 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public bool isPause; //Field offset: 0x18
		[Nullable(0)]
		public Module <>4__this; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		private int <index>5__2; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnRemoteConfigUpdated>d__156 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		private IFeatureApplication <featureApplication>5__2; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<SayKitRemoteConfig> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RemoteConfigMigrate>d__194 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<SayKitRemoteConfig> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string sourceVersion; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private <>c__DisplayClass194_0 <>8__1; //Field offset: 0x30
		[Nullable(0)]
		private Action <handler>5__2; //Field offset: 0x38
		private Awaiter <>u__1; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<SayKitRemoteConfig> <>u__2; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RemoteConfigUpdate>d__193 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<SayKitRemoteConfig> <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x20
		[Nullable(0)]
		private <>c__DisplayClass193_0 <>8__1; //Field offset: 0x28
		[Nullable(0)]
		private Action <handler>5__2; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<SayKitRemoteConfig> <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RestartModules>d__177 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		private Awaiter <>u__1; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryCheckProfileAsync>d__157 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		private IFeatureApplication <featureApplication>5__2; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string CACHED_CONFIG_KEY = "CACHED_VERSIONS"; //Field offset: 0x0
	private static List<IModule> _modules; //Field offset: 0x0
	public const BackendType SwitchBackendType = 2; //Field offset: 0x0
	private const string _PREFS_LAST_SESSION = "LAST_SESSION"; //Field offset: 0x0
	private static GameObject _gameObject; //Field offset: 0x8
	private static CancellationTokenSource _cancellationTokenSource; //Field offset: 0x10
	[CompilerGenerated]
	private static IConfig <Config>k__BackingField; //Field offset: 0x18
	public static ILocalization Localization; //Field offset: 0x20
	[CompilerGenerated]
	private static IRemoteConfigOverwrite <RemoteConfigOverwrite>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private static IFeatureCollection <Features>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private static INetwork <Network>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private static ISound <Sound>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private static IUI <UI>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private static IAssets <Assets>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private static ITMProAddressable <TMPAddressable>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private static IData <Data>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private static ITime <Time>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private static IAnalytics <Analytics>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private static INotification <Notification>k__BackingField; //Field offset: 0x78
	[Nullable(2)]
	private static string _sessionId; //Field offset: 0x80
	private static bool isTestMode; //Field offset: 0x88
	[CompilerGenerated]
	private static int <Frame>k__BackingField; //Field offset: 0x8C
	[CompilerGenerated]
	[Nullable(2)]
	private static string <PlayerId>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[Nullable(2)]
	private static string <DeviceId>k__BackingField; //Field offset: 0x98
	[Nullable(2)]
	private static string _playerIdCached; //Field offset: 0xA0
	private static string _sessionIdCached; //Field offset: 0xA8
	[CompilerGenerated]
	private static GameMode <GameMode>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private static int <TechGroup>k__BackingField; //Field offset: 0xB4
	[CompilerGenerated]
	private static bool <IsBanned>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[Nullable(2)]
	private static string <ServerVersion>k__BackingField; //Field offset: 0xC0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private static IDictionary<String, VersionConfig> _versionsCache; //Field offset: 0xC8
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private static IDictionary<Int32, VersionConfig> _versionsByIdCache; //Field offset: 0xD0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private static IReadOnlyList<VersionConfig> _versions; //Field offset: 0xD8
	private static readonly List<FieldInfo> Fields; //Field offset: 0xE0
	[CompilerGenerated]
	private static bool <IsInitialize>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	[Nullable(2)]
	private static Action OnInitialized; //Field offset: 0xF0
	private static bool _isPause; //Field offset: 0xF8
	[CompilerGenerated]
	private static bool <HasFocus>k__BackingField; //Field offset: 0xF9
	[CompilerGenerated]
	private static bool <IsLoadingComplete>k__BackingField; //Field offset: 0xFA
	[CompilerGenerated]
	[Nullable(2)]
	private static Action OnLoaded; //Field offset: 0x100
	[Nullable(2)]
	public static SayKitRemoteConfig RemoteConfig; //Field offset: 0x108
	[CompilerGenerated]
	private static int <ConfigIDStart>k__BackingField; //Field offset: 0x110
	[Nullable(2)]
	private static SayKitRemoteConfig _cachedRemoteConfig; //Field offset: 0x118
	private static Nullable<Single> _timePreviousUpdate; //Field offset: 0x120
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	private static Action<SayKitRemoteConfig> RemoteConfigUpdated; //Field offset: 0x128
	[SerializeField]
	private List<AssetReferenceGameObject> modulesRef; //Field offset: 0x20
	private bool isResumeInProgress; //Field offset: 0x28
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1})]
	private readonly List<AsyncOperationHandle`1<GameObject>> _handles; //Field offset: 0x30

	[Nullable(2)]
	public static event Action OnInitialized
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 add { } //Length: 220
		[CompilerGenerated]
		[NullableContext(2)]
		 remove { } //Length: 220
	}

	[Nullable(2)]
	public static event Action OnLoaded
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 add { } //Length: 220
		[CompilerGenerated]
		[NullableContext(2)]
		 remove { } //Length: 220
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	public static event Action<SayKitRemoteConfig> RemoteConfigUpdated
	{
		[CompilerGenerated]
		 add { } //Length: 244
		[CompilerGenerated]
		 remove { } //Length: 244
	}

	public static int ABGroup
	{
		 get { } //Length: 148
	}

	public private static IAnalytics Analytics
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public private static IAssets Assets
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static BackendType BackendType
	{
		 get { } //Length: 272
		 set { } //Length: 120
	}

	public private static IConfig Config
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static int ConfigIDCurrent
	{
		 get { } //Length: 136
	}

	public private static int ConfigIDStart
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 92
	}

	public private static IData Data
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	[Nullable(2)]
	public private static string DeviceId
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 88
		[CompilerGenerated]
		[NullableContext(2)]
		private set { } //Length: 96
	}

	public private static IFeatureCollection Features
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public private static int Frame
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 92
	}

	[PublicAPI]
	public private static GameMode GameMode
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 92
	}

	public private static bool HasFocus
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static string Idfa
	{
		 get { } //Length: 80
	}

	public private static bool IsBanned
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static bool IsCopyDataToStage
	{
		 get { } //Length: 120
		 set { } //Length: 132
	}

	public private static bool IsInitialize
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public private static bool IsLoadingComplete
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static bool IsPause
	{
		 get { } //Length: 180
	}

	public static bool IsTestMode
	{
		 get { } //Length: 88
	}

	public private static INetwork Network
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public private static INotification Notification
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public override int Order
	{
		 get { } //Length: 8
	}

	[Nullable(2)]
	public private static string PlayerId
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 88
		[CompilerGenerated]
		[NullableContext(2)]
		private set { } //Length: 96
	}

	[Nullable(2)]
	public static string PlayerIdCached
	{
		[NullableContext(2)]
		 get { } //Length: 244
		[NullableContext(2)]
		 set { } //Length: 236
	}

	public private static IRemoteConfigOverwrite RemoteConfigOverwrite
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	[Nullable(2)]
	public private static string ServerVersion
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 88
		[CompilerGenerated]
		[NullableContext(2)]
		private set { } //Length: 96
	}

	public static string SessionId
	{
		 get { } //Length: 232
	}

	public static string SessionIdCached
	{
		 get { } //Length: 264
		 set { } //Length: 232
	}

	public private static ISound Sound
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public private static int TechGroup
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 92
	}

	public private static ITime Time
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public private static ITMProAddressable TMPAddressable
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static CancellationToken Token
	{
		 get { } //Length: 184
	}

	public private static IUI UI
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public static IReadOnlyList<VersionConfig> Versions
	{
		 get { } //Length: 656
	}

	private static Module() { }

	public Module() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static void add_OnInitialized(Action value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static void add_OnLoaded(Action value) { }

	[CompilerGenerated]
	public static void add_RemoteConfigUpdated(Action<SayKitRemoteConfig> value) { }

	public static void AntiCheatDetected() { }

	private void Awake() { }

	private static void CreateModules() { }

	private void FixedUpdate() { }

	public static int get_ABGroup() { }

	[CompilerGenerated]
	public static IAnalytics get_Analytics() { }

	[CompilerGenerated]
	public static IAssets get_Assets() { }

	public static BackendType get_BackendType() { }

	[CompilerGenerated]
	public static IConfig get_Config() { }

	public static int get_ConfigIDCurrent() { }

	[CompilerGenerated]
	public static int get_ConfigIDStart() { }

	[CompilerGenerated]
	public static IData get_Data() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static string get_DeviceId() { }

	[CompilerGenerated]
	public static IFeatureCollection get_Features() { }

	[CompilerGenerated]
	public static int get_Frame() { }

	[CompilerGenerated]
	public static GameMode get_GameMode() { }

	[CompilerGenerated]
	public static bool get_HasFocus() { }

	public static string get_Idfa() { }

	[CompilerGenerated]
	public static bool get_IsBanned() { }

	public static bool get_IsCopyDataToStage() { }

	[CompilerGenerated]
	public static bool get_IsInitialize() { }

	[CompilerGenerated]
	public static bool get_IsLoadingComplete() { }

	public static bool get_IsPause() { }

	public static bool get_IsTestMode() { }

	[CompilerGenerated]
	public static INetwork get_Network() { }

	[CompilerGenerated]
	public static INotification get_Notification() { }

	public override int get_Order() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static string get_PlayerId() { }

	[NullableContext(2)]
	public static string get_PlayerIdCached() { }

	[CompilerGenerated]
	public static IRemoteConfigOverwrite get_RemoteConfigOverwrite() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static string get_ServerVersion() { }

	public static string get_SessionId() { }

	public static string get_SessionIdCached() { }

	[CompilerGenerated]
	public static ISound get_Sound() { }

	[CompilerGenerated]
	public static int get_TechGroup() { }

	[CompilerGenerated]
	public static ITime get_Time() { }

	[CompilerGenerated]
	public static ITMProAddressable get_TMPAddressable() { }

	public static CancellationToken get_Token() { }

	[CompilerGenerated]
	public static IUI get_UI() { }

	public static IReadOnlyList<VersionConfig> get_Versions() { }

	public static string GetFullVersion() { }

	public static string GetUserCountry() { }

	[NullableContext(2)]
	public static string GetVersion(int versionId) { }

	public static int GetVersionId(string version) { }

	[AsyncStateMachine(typeof(<Initialize>d__138))]
	private UniTask Initialize() { }

	private static void InitializeModules() { }

	[AsyncStateMachine(typeof(<InitRemoteConfig>d__197))]
	[NullableContext(0)]
	public static UniTask<Boolean> InitRemoteConfig() { }

	[AsyncStateMachine(typeof(<InitRemoteConfigCached>d__196))]
	public static UniTask InitRemoteConfigCached(CancellationToken cancellationToken) { }

	private void InstantiateModules() { }

	public static bool IsSayKitInterstitialAvailable(string place) { }

	public static bool IsSayKitRewardedAvailable(string place) { }

	public static bool IsSayKitRewardedPlacementAvailable(string place) { }

	private void LateUpdate() { }

	[AsyncStateMachine(typeof(<MigrateRemoteConfig>d__195))]
	public static UniTask MigrateRemoteConfig(string sourceVersion, CancellationToken cancellationToken) { }

	private static void ModuleRegister(IModule module) { }

	public static void ModuleUnregister(IModule module) { }

	private static void NewSession() { }

	[AsyncStateMachine(typeof(<ObserveLoadingComplete>d__168))]
	private UniTask ObserveLoadingComplete() { }

	private void OnApplicationFocus(bool hasFocus) { }

	private void OnApplicationPause(bool pauseStatus) { }

	private void OnApplicationQuit() { }

	[AsyncStateMachine(typeof(<OnApplicationStateChanged>d__162))]
	private UniTask OnApplicationStateChanged(bool isPause, CancellationToken token) { }

	private void OnDestroy() { }

	[AsyncStateMachine(typeof(<OnRemoteConfigUpdated>d__156))]
	public static UniTask OnRemoteConfigUpdated() { }

	[AsyncStateMachine(typeof(<RemoteConfigMigrate>d__194))]
	private static UniTask<SayKitRemoteConfig> RemoteConfigMigrate(string sourceVersion, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<RemoteConfigUpdate>d__193))]
	private static UniTask<SayKitRemoteConfig> RemoteConfigUpdate(CancellationToken cancellationToken) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static void remove_OnInitialized(Action value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static void remove_OnLoaded(Action value) { }

	[CompilerGenerated]
	public static void remove_RemoteConfigUpdated(Action<SayKitRemoteConfig> value) { }

	public static void Reset() { }

	[AsyncStateMachine(typeof(<RestartModules>d__177))]
	public static UniTask RestartModules() { }

	public static void ResumeApplication() { }

	public static void SayKitShowInterstitial(string place, Action onCloseCallback) { }

	public static void SayKitShowRewarded(string place, Action<Boolean> onCloseCallback) { }

	[CompilerGenerated]
	private static void set_Analytics(IAnalytics value) { }

	[CompilerGenerated]
	private static void set_Assets(IAssets value) { }

	public static void set_BackendType(BackendType value) { }

	[CompilerGenerated]
	private static void set_Config(IConfig value) { }

	[CompilerGenerated]
	private static void set_ConfigIDStart(int value) { }

	[CompilerGenerated]
	private static void set_Data(IData value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	private static void set_DeviceId(string value) { }

	[CompilerGenerated]
	private static void set_Features(IFeatureCollection value) { }

	[CompilerGenerated]
	private static void set_Frame(int value) { }

	[CompilerGenerated]
	private static void set_GameMode(GameMode value) { }

	[CompilerGenerated]
	private static void set_HasFocus(bool value) { }

	[CompilerGenerated]
	private static void set_IsBanned(bool value) { }

	public static void set_IsCopyDataToStage(bool value) { }

	[CompilerGenerated]
	private static void set_IsInitialize(bool value) { }

	[CompilerGenerated]
	private static void set_IsLoadingComplete(bool value) { }

	[CompilerGenerated]
	private static void set_Network(INetwork value) { }

	[CompilerGenerated]
	private static void set_Notification(INotification value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	private static void set_PlayerId(string value) { }

	[NullableContext(2)]
	public static void set_PlayerIdCached(string value) { }

	[CompilerGenerated]
	private static void set_RemoteConfigOverwrite(IRemoteConfigOverwrite value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	private static void set_ServerVersion(string value) { }

	public static void set_SessionIdCached(string value) { }

	[CompilerGenerated]
	private static void set_Sound(ISound value) { }

	[CompilerGenerated]
	private static void set_TechGroup(int value) { }

	[CompilerGenerated]
	private static void set_Time(ITime value) { }

	[CompilerGenerated]
	private static void set_TMPAddressable(ITMProAddressable value) { }

	[CompilerGenerated]
	private static void set_UI(IUI value) { }

	public static void SetDeviceID(string deviceId) { }

	public static void SetExperimentsDeviceId(string deviceId) { }

	[PublicAPI]
	public static void SetGameplay(GameMode gameMode) { }

	public static void SetLocalizationProvider(ILocalization localization) { }

	public static void SetPlayerId(string playerId, bool isBanned) { }

	public static void SetServerVersion(string version) { }

	public static void SetVersions(List<VersionConfig> versions) { }

	private void Start() { }

	public static void TokenCancel() { }

	[AsyncStateMachine(typeof(<TryCheckProfileAsync>d__157))]
	private static UniTask TryCheckProfileAsync(CancellationToken token) { }

	private void Update() { }

}

