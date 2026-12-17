namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class NetworkService
{
	[CompilerGenerated]
	private struct <GetAsByteArray>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public int timeout; //Field offset: 0x20
		[Nullable(0)]
		public string url; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Action<Byte[], String> responseCallback; //Field offset: 0x30
		[Nullable(0)]
		private HttpClient <httpClient>5__2; //Field offset: 0x38
		[Nullable(0)]
		private ConfiguredTaskAwaiter<HttpResponseMessage> <>u__1; //Field offset: 0x40
		[Nullable(0)]
		private TaskAwaiter<Byte[]> <>u__2; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetAsString>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public int timeout; //Field offset: 0x20
		[Nullable(0)]
		public string url; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Action<String, String> responseCallback; //Field offset: 0x30
		[Nullable(0)]
		private HttpClient <httpClient>5__2; //Field offset: 0x38
		[Nullable(0)]
		private ConfiguredTaskAwaiter<HttpResponseMessage> <>u__1; //Field offset: 0x40
		[Nullable(0)]
		private TaskAwaiter<String> <>u__2; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <PatchAsync>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string username; //Field offset: 0x20
		[Nullable(0)]
		public string password; //Field offset: 0x28
		[Nullable(0)]
		public string url; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Action<String, String> responseCallback; //Field offset: 0x38
		[Nullable(0)]
		private HttpClient <client>5__2; //Field offset: 0x40
		[Nullable(0)]
		private TaskAwaiter<HttpResponseMessage> <>u__1; //Field offset: 0x48
		[Nullable(0)]
		private TaskAwaiter<String> <>u__2; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Post>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public int timeout; //Field offset: 0x20
		[Nullable(0)]
		public string url; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Dictionary<String, String> form; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<Int32, String> responseCallback; //Field offset: 0x38
		[Nullable(0)]
		private HttpClient <httpClient>5__2; //Field offset: 0x40
		[Nullable(0)]
		private ConfiguredTaskAwaiter<HttpResponseMessage> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Post>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public int timeout; //Field offset: 0x20
		[Nullable(0)]
		public string json; //Field offset: 0x28
		[Nullable(0)]
		public string url; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Action<String, String> responseCallback; //Field offset: 0x38
		[Nullable(0)]
		private HttpClient <httpClient>5__2; //Field offset: 0x40
		[Nullable(0)]
		private ConfiguredTaskAwaiter<HttpResponseMessage> <>u__1; //Field offset: 0x48
		[Nullable(0)]
		private TaskAwaiter<String> <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private static NetworkReachability <InternetReachability>k__BackingField; //Field offset: 0x0

	public static NetworkReachability InternetReachability
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		 set { } //Length: 76
	}

	public NetworkService() { }

	[CompilerGenerated]
	public static NetworkReachability get_InternetReachability() { }

	[AsyncStateMachine(typeof(<GetAsByteArray>d__11))]
	public static Task GetAsByteArray(string url, int timeout, Action<Byte[], String> responseCallback) { }

	[AsyncStateMachine(typeof(<GetAsString>d__10))]
	public static Task GetAsString(string url, int timeout, Action<String, String> responseCallback) { }

	private static HttpClientHandler GetClientHandler() { }

	public static int GetInternetReachabilityState() { }

	[AsyncStateMachine(typeof(<PatchAsync>d__6))]
	public static Task PatchAsync(string url, string username, string password, Action<String, String> responseCallback = null) { }

	[AsyncStateMachine(typeof(<Post>d__8))]
	public static Task Post(string url, int timeout, Dictionary<String, String> form, Action<Int32, String> responseCallback) { }

	[AsyncStateMachine(typeof(<Post>d__9))]
	public static Task Post(string url, int timeout, string json, Action<String, String> responseCallback) { }

	public static ValueTuple<String, String> PostWithHeaders(string url, string body, int timeout) { }

	[CompilerGenerated]
	public static void set_InternetReachability(NetworkReachability value) { }

}

