namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public sealed class Log : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static ShareResultCallback <>9__31_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <LogsShare>b__31_0(ShareResult result, string shareTarget) { }

	}

	[CompilerGenerated]
	private struct <LoopSaveLogs>d__29 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Enumerator<String> <>7__wrap1; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(2)]
	public static readonly ILogger DefaultLogger; //Field offset: 0x0
	public const string CATEGORY_LOCALIZATION = "Localization"; //Field offset: 0x0
	public const string CATEGORY_FEATURE = "Feature"; //Field offset: 0x0
	public const string CATEGORY_SUPPORT = "Support"; //Field offset: 0x0
	public const string CATEGORY_TUTORIAL = "Tutorial"; //Field offset: 0x0
	public const string CATEGORY_CREATE_MANAGER = "CreateManager"; //Field offset: 0x0
	public const string CATEGORY_PERFORMANCE = "Perf"; //Field offset: 0x0
	public const string CATEGORY_NOTIFICATIONS = "Notifications"; //Field offset: 0x0
	public const string CATEGORY_ANALYTICS = "Analytics"; //Field offset: 0x0
	public const string CATEGORY_EVENTS = "Events"; //Field offset: 0x0
	public const string CATEGORY_IAP = "IAP"; //Field offset: 0x0
	public const string CATEGORY_APP = "App"; //Field offset: 0x0
	public const string CATEGORY_UI = "UI"; //Field offset: 0x0
	public const string CATEGORY_HTTP = "Http"; //Field offset: 0x0
	public const string CATEGORY_NETWORK = "Network"; //Field offset: 0x0
	public const string CATEGORY_CONFIG = "Config"; //Field offset: 0x0
	public const string CATEGORY_DATA = "Data"; //Field offset: 0x0
	public const string CATEGORY_ADS = "Ads"; //Field offset: 0x0
	private static readonly string LogsPath; //Field offset: 0x8
	[Nullable(2)]
	private static string _filePath; //Field offset: 0x10
	[Nullable(2)]
	private static FileStream _fileStream; //Field offset: 0x18
	[Nullable(2)]
	private static StreamWriter _streamWriter; //Field offset: 0x20
	[Nullable(2)]
	private static CancellationTokenSource _cancellationTokenSource; //Field offset: 0x28
	private static readonly List<String> Lines; //Field offset: 0x30
	private static readonly List<String> LinesForSave; //Field offset: 0x38

	private static Log() { }

	public Log() { }

	public static void Cancel() { }

	[NullableContext(2)]
	public static ILogger GetLogger() { }

	public static ILogger GetLogger(string categoryName, string typeName) { }

	[NullableContext(2)]
	public static ILogger GetLogger(string categoryName) { }

	public static void Initialize() { }

	public static void LogsClear() { }

	public static void LogsShare() { }

	[AsyncStateMachine(typeof(<LoopSaveLogs>d__29))]
	private static Task LoopSaveLogs(CancellationToken cancellationToken) { }

	public static void Write(string line) { }

}

