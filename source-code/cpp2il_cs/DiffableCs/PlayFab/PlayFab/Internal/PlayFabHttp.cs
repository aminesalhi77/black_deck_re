namespace PlayFab.Internal;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class PlayFabHttp : SingletonMonoBehaviour<PlayFabHttp>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		[Nullable(0)]
		public CallRequestContainer reqContainer; //Field offset: 0x0
		[Nullable(0)]
		public ISerializerPlugin serializer; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<TResult> resultCallback; //Field offset: 0x0

		public <>c__DisplayClass23_0`1() { }

		internal void <_MakeApiCall>b__0() { }

		internal void <_MakeApiCall>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <SendScreenTimeEvents>d__17 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		public float secondsBetweenBatches; //Field offset: 0x20
		[Nullable(0)]
		private WaitForSeconds <delay>5__2; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <SendScreenTimeEvents>d__17(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[NullableContext(0)]
	internal sealed class ApiProcessErrorEvent : MulticastDelegate
	{

		public ApiProcessErrorEvent(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(PlayFabRequestCommon request, PlayFabError error, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(PlayFabRequestCommon request, PlayFabError error) { }

	}

	[NullableContext(0)]
	internal sealed class ApiProcessingEvent : MulticastDelegate
	{

		public ApiProcessingEvent`1(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(TEventArgs e, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(TEventArgs e) { }

	}

	private static List<CallRequestContainer> _apiCallQueue; //Field offset: 0x0
	private const float delayBetweenBatches = 5; //Field offset: 0x0
	[CompilerGenerated]
	private static ApiProcessingEvent<ApiProcessingEventArgs> ApiProcessingEventHandler; //Field offset: 0x8
	[CompilerGenerated]
	private static ApiProcessErrorEvent ApiProcessingErrorEventHandler; //Field offset: 0x10
	public static readonly Dictionary<String, String> GlobalHeaderInjection; //Field offset: 0x18
	private static IPlayFabLogger _logger; //Field offset: 0x20
	private static IScreenTimeTracker screenTimeTracker; //Field offset: 0x28
	private readonly Queue<IEnumerator> _injectedCoroutines; //Field offset: 0x28
	private readonly Queue<Action> _injectedAction; //Field offset: 0x30

	public static event ApiProcessErrorEvent ApiProcessingErrorEventHandler
	{
		[CompilerGenerated]
		 add { } //Length: 220
		[CompilerGenerated]
		 remove { } //Length: 220
	}

	public static event ApiProcessingEvent<ApiProcessingEventArgs> ApiProcessingEventHandler
	{
		[CompilerGenerated]
		 add { } //Length: 244
		[CompilerGenerated]
		 remove { } //Length: 244
	}

	private static void _MakeApiCall(string apiEndpoint, string fullUrl, PlayFabRequestCommon request, AuthType authType, Action<TResult> resultCallback, Action<PlayFabError> errorCallback, object customData, Dictionary<String, String> extraHeaders, bool allowQueueing, PlayFabAuthenticationContext authenticationContext, PlayFabApiSettings apiSettings, IPlayFabInstanceApi instanceApi) { }

	private static PlayFabHttp() { }

	public PlayFabHttp() { }

	[CompilerGenerated]
	public static void add_ApiProcessingErrorEventHandler(ApiProcessErrorEvent value) { }

	[CompilerGenerated]
	public static void add_ApiProcessingEventHandler(ApiProcessingEvent<ApiProcessingEventArgs> value) { }

	public static void ClearAllEvents() { }

	protected private static PlayFabError GeneratePlayFabError(string apiEndpoint, string json, object customData) { }

	public static int GetPendingMessages() { }

	public static void InitializeHttp() { }

	public static void InitializeLogger(IPlayFabLogger setLogger = null) { }

	public static void InitializeScreenTimeTracker(string entityId, string entityType, string playFabUserId) { }

	public void InjectInUnityThread(Action action) { }

	public void InjectInUnityThread(IEnumerator x) { }

	protected private static void MakeApiCall(string apiEndpoint, PlayFabRequestCommon request, AuthType authType, Action<TResult> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null, PlayFabAuthenticationContext authenticationContext = null, PlayFabApiSettings apiSettings = null, IPlayFabInstanceApi instanceApi = null) { }

	protected private static void MakeApiCallWithFullUri(string fullUri, PlayFabRequestCommon request, AuthType authType, Action<TResult> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null, PlayFabAuthenticationContext authenticationContext = null, PlayFabApiSettings apiSettings = null, IPlayFabInstanceApi instanceApi = null) { }

	public void OnApplicationFocus(bool isFocused) { }

	public void OnApplicationQuit() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	internal void OnPlayFabApiResult(CallRequestContainer reqContainer) { }

	[CompilerGenerated]
	public static void remove_ApiProcessingErrorEventHandler(ApiProcessErrorEvent value) { }

	[CompilerGenerated]
	public static void remove_ApiProcessingEventHandler(ApiProcessingEvent<ApiProcessingEventArgs> value) { }

	protected private static void SendErrorEvent(PlayFabRequestCommon request, PlayFabError error) { }

	protected private static void SendEvent(string apiEndpoint, PlayFabRequestCommon request, PlayFabResultCommon result, ApiProcessingEventType eventType) { }

	[IteratorStateMachine(typeof(<SendScreenTimeEvents>d__17))]
	private static IEnumerator SendScreenTimeEvents(float secondsBetweenBatches) { }

	public static void SimpleGetCall(string fullUrl, Action<Byte[]> successCallback, Action<String> errorCallback) { }

	public static void SimplePostCall(string fullUrl, Byte[] payload, Action<Byte[]> successCallback, Action<String> errorCallback) { }

	public static void SimplePutCall(string fullUrl, Byte[] payload, Action<Byte[]> successCallback, Action<String> errorCallback) { }

	private void Update() { }

}

