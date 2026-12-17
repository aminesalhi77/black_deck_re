namespace BlackDeck.Network;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class NetworkNakamaUtils
{
	[CompilerGenerated]
	private struct <RequestPlayFabLink>d__2 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<JObject> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ISession session; //Field offset: 0x20
		[Nullable(0)]
		public IClient client; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(0)]
		private string <key>5__2; //Field offset: 0x38
		[Nullable(0)]
		private TaskAwaiter<IApiStorageObjects> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WritePlayFabLink>d__1 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string id; //Field offset: 0x18
		[Nullable(0)]
		public string token; //Field offset: 0x20
		public bool delete; //Field offset: 0x28
		[Nullable(0)]
		public ISession session; //Field offset: 0x30
		[Nullable(0)]
		public IClient client; //Field offset: 0x38
		public CancellationToken cancellationToken; //Field offset: 0x40
		[Nullable(0)]
		private string <json>5__2; //Field offset: 0x48
		[Nullable(0)]
		private string <key>5__3; //Field offset: 0x50
		[Nullable(0)]
		private TaskAwaiter<IApiStorageObjectAcks> <>u__1; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string KEY_LINK_PF = "pf_link_{0}"; //Field offset: 0x0
	internal static readonly Utf16PreparedFormat<String, String, String> FormatForHash; //Field offset: 0x0
	internal static readonly Utf16PreparedFormat<String, String> FormatSecure; //Field offset: 0x8

	private static NetworkNakamaUtils() { }

	internal static Dictionary<String, String> CreateSessionVars(string token) { }

	[AsyncStateMachine(typeof(<RequestPlayFabLink>d__2))]
	internal static UniTask<JObject> RequestPlayFabLink(IClient client, ISession session, CancellationToken cancellationToken) { }

	[Extension]
	internal static void UpdateParameters(NetworkParametersBase parametersBase, NetworkNakamaContext context = null) { }

	[AsyncStateMachine(typeof(<WritePlayFabLink>d__1))]
	internal static UniTask WritePlayFabLink(IClient client, ISession session, string id, string token, bool delete, CancellationToken cancellationToken) { }

}

