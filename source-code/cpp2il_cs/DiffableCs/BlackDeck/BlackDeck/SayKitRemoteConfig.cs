namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class SayKitRemoteConfig
{
	[CompilerGenerated]
	private struct <GetJsonFromPersistent>d__40 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x20
		[Nullable(0)]
		private TaskAwaiter<String> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetJsonFromResources>d__39 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<Object> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Load>d__44 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<SayKitRemoteConfig> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public SayKitGameConfig config; //Field offset: 0x20
		public BackendType backendType; //Field offset: 0x28
		private int <updateTime>5__2; //Field offset: 0x2C
		private int <variation>5__3; //Field offset: 0x30
		private int <abTest>5__4; //Field offset: 0x34
		private int <miniGame>5__5; //Field offset: 0x38
		[Nullable(0)]
		private string <settingsJson>5__6; //Field offset: 0x40
		[Nullable(0)]
		private string <networkJson>5__7; //Field offset: 0x48
		[Nullable(0)]
		private string <mailJson>5__8; //Field offset: 0x50
		[Nullable(0)]
		private string <abTagsJson>5__9; //Field offset: 0x58
		[Nullable(0)]
		private SayKitSettingsConfig <settings>5__10; //Field offset: 0x60
		[Nullable(0)]
		private SayKitNetworkConfig <network>5__11; //Field offset: 0x68
		[Nullable(0)]
		private MailConfig <mail>5__12; //Field offset: 0x70
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private String[] <abTags>5__13; //Field offset: 0x78
		private Awaiter <>u__1; //Field offset: 0x80

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LoadLocal>d__43 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<SayKitRemoteConfig> <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x20
		public BackendType backendType; //Field offset: 0x28
		private SayKitRemoteConfigType <type>5__2; //Field offset: 0x2C
		private int <updateTime>5__3; //Field offset: 0x30
		private int <variation>5__4; //Field offset: 0x34
		private int <abTest>5__5; //Field offset: 0x38
		private int <miniGame>5__6; //Field offset: 0x3C
		[Nullable(0)]
		private string <settingsJson>5__7; //Field offset: 0x40
		[Nullable(0)]
		private string <networkJson>5__8; //Field offset: 0x48
		[Nullable(0)]
		private string <mailJson>5__9; //Field offset: 0x50
		[Nullable(0)]
		private string <jsonAbTags>5__10; //Field offset: 0x58
		[Nullable(0)]
		private SayKitSettingsConfig <settings>5__11; //Field offset: 0x60
		[Nullable(0)]
		private SayKitNetworkConfig <network>5__12; //Field offset: 0x68
		[Nullable(0)]
		private MailConfig <mail>5__13; //Field offset: 0x70
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private String[] <abTags>5__14; //Field offset: 0x78
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		private Awaiter<String> <>u__1; //Field offset: 0x80
		private Awaiter <>u__2; //Field offset: 0x98

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public readonly SayKitRemoteConfigType Type; //Field offset: 0x10
	[SerializeField]
	public int UpdateTime; //Field offset: 0x14
	[SerializeField]
	public int Variation; //Field offset: 0x18
	[SerializeField]
	private int abTest; //Field offset: 0x1C
	[SerializeField]
	private int miniGame; //Field offset: 0x20
	[SerializeField]
	private String[] abTags; //Field offset: 0x28
	[SerializeField]
	private SayKitSettingsConfig settings; //Field offset: 0x30
	[SerializeField]
	private MailConfig mail; //Field offset: 0x38
	[SerializeField]
	private SayKitNetworkConfig network; //Field offset: 0x40
	private readonly string _jsonSettings; //Field offset: 0x48
	private readonly string _jsonMail; //Field offset: 0x50
	private readonly string _jsonNetwork; //Field offset: 0x58
	private readonly string _jsonAbTags; //Field offset: 0x60

	public String[] ABTags
	{
		 get { } //Length: 8
	}

	public int ABTest
	{
		 get { } //Length: 8
	}

	public MailConfig Mail
	{
		 get { } //Length: 8
	}

	public int MiniGame
	{
		 get { } //Length: 8
	}

	public SayKitNetworkConfig Network
	{
		 get { } //Length: 8
	}

	public SayKitSettingsConfig Settings
	{
		 get { } //Length: 8
	}

	private SayKitRemoteConfig(SayKitRemoteConfigType type, int updateTime, int variation, int abGroup, int miniGame, SayKitSettingsConfig settings, string jsonSettings, SayKitNetworkConfig network, String[] abTags, string jsonNetwork, MailConfig mail, string jsonMail, string jsonABTags) { }

	public static bool Compare(SayKitRemoteConfig config0, SayKitRemoteConfig config1) { }

	public String[] get_ABTags() { }

	public int get_ABTest() { }

	public MailConfig get_Mail() { }

	public int get_MiniGame() { }

	public SayKitNetworkConfig get_Network() { }

	public SayKitSettingsConfig get_Settings() { }

	private static string GetAbTags(JObject config, BackendType backendType) { }

	private static string GetAbTags(SayKitGameConfig config, BackendType backendType) { }

	private static int GetABTest(JObject config, BackendType backendType) { }

	private static int GetABTest(SayKitGameConfig config, BackendType backendType) { }

	[AsyncStateMachine(typeof(<GetJsonFromPersistent>d__40))]
	private static UniTask<String> GetJsonFromPersistent(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<GetJsonFromResources>d__39))]
	private static UniTask<String> GetJsonFromResources(CancellationToken cancellationToken) { }

	private static string GetMail(SayKitGameConfig config, BackendType backendType) { }

	private static string GetMail(JObject config, BackendType backendType) { }

	private static int GetMiniGame(JObject config, BackendType backendType) { }

	private static int GetMiniGame(SayKitGameConfig config, BackendType backendType) { }

	private static string GetNetwork(SayKitGameConfig config, BackendType backendType) { }

	private static string GetNetwork(JObject config, BackendType backendType) { }

	private static string GetSettings(SayKitGameConfig config, BackendType backendType) { }

	private static string GetSettings(JObject config, BackendType backendType) { }

	private static int GetUpdateTime(JObject config) { }

	private static int GetVariation(JObject config) { }

	[AsyncStateMachine(typeof(<Load>d__44))]
	public static UniTask<SayKitRemoteConfig> Load(SayKitGameConfig config, BackendType backendType) { }

	[AsyncStateMachine(typeof(<LoadLocal>d__43))]
	public static UniTask<SayKitRemoteConfig> LoadLocal(BackendType backendType, CancellationToken cancellationToken) { }

}

