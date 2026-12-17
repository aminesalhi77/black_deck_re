namespace PlayFab.Internal;

[Nullable(0)]
[NullableContext(1)]
public class PlayFabWebRequest : ITransportPlugin, IPlayFabPlugin
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		[Nullable(0)]
		public PlayFabWebRequest <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public string fullUrl; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<Byte[]> successCallback; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<String> errorCallback; //Field offset: 0x28

		public <>c__DisplayClass21_0() { }

		internal void <SimpleGetCall>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		[Nullable(0)]
		public PlayFabWebRequest <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public string fullUrl; //Field offset: 0x18
		[Nullable(0)]
		public Byte[] payload; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<Byte[]> successCallback; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<String> errorCallback; //Field offset: 0x30

		public <>c__DisplayClass22_0() { }

		internal void <SimplePutCall>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		[Nullable(0)]
		public PlayFabWebRequest <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public string fullUrl; //Field offset: 0x18
		[Nullable(0)]
		public Byte[] payload; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<Byte[]> successCallback; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<String> errorCallback; //Field offset: 0x30

		public <>c__DisplayClass23_0() { }

		internal void <SimplePostCall>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass30_0
	{
		[Nullable(0)]
		public CallRequestContainer reqContainer; //Field offset: 0x10

		public <>c__DisplayClass30_0() { }

		internal void <QueueRequestError>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass31_0
	{
		[Nullable(0)]
		public CallRequestContainer reqContainer; //Field offset: 0x10

		public <>c__DisplayClass31_0() { }

		internal void <ProcessJsonResponse>b__0() { }

		internal void <ProcessJsonResponse>b__1() { }

	}

	private static readonly Queue<Action> ResultQueueTransferThread; //Field offset: 0x0
	private static readonly Queue<Action> ResultQueueMainThread; //Field offset: 0x8
	private static readonly List<CallRequestContainer> ActiveRequests; //Field offset: 0x10
	private static bool certValidationSet; //Field offset: 0x18
	private static Thread _requestQueueThread; //Field offset: 0x20
	private static readonly object _ThreadLock; //Field offset: 0x28
	private static readonly TimeSpan ThreadKillTimeout; //Field offset: 0x30
	private static DateTime _threadKillTime; //Field offset: 0x38
	private static bool _isApplicationPlaying; //Field offset: 0x40
	private static int _activeCallCount; //Field offset: 0x44
	private static string _unityVersion; //Field offset: 0x48
	private bool _isInitialized; //Field offset: 0x10

	public static RemoteCertificateValidationCallback CustomCertValidationHook
	{
		 set { } //Length: 144
	}

	public override bool IsInitialized
	{
		 get { } //Length: 8
	}

	private static PlayFabWebRequest() { }

	public PlayFabWebRequest() { }

	private static bool AcceptAllCertifications(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { }

	private static void ActivateThreadWorker() { }

	public override bool get_IsInitialized() { }

	public override int GetPendingMessages() { }

	public override void Initialize() { }

	public override void MakeApiCall(object reqContainerObj) { }

	public override void OnDestroy() { }

	private static void Post(CallRequestContainer reqContainer) { }

	private static void ProcessHttpResponse(CallRequestContainer reqContainer) { }

	private static void ProcessJsonResponse(CallRequestContainer reqContainer) { }

	private static void QueueRequestError(CallRequestContainer reqContainer) { }

	private static string ResponseToString(WebResponse webResponse) { }

	public static void set_CustomCertValidationHook(RemoteCertificateValidationCallback value) { }

	private void SetupCertificates() { }

	public override void SimpleGetCall(string fullUrl, Action<Byte[]> successCallback, Action<String> errorCallback) { }

	private void SimpleHttpsWorker(string httpMethod, string fullUrl, Byte[] payload, Action<Byte[]> successCallback, Action<String> errorCallback) { }

	public override void SimplePostCall(string fullUrl, Byte[] payload, Action<Byte[]> successCallback, Action<String> errorCallback) { }

	public override void SimplePutCall(string fullUrl, Byte[] payload, Action<Byte[]> successCallback, Action<String> errorCallback) { }

	public static void SkipCertificateValidation() { }

	public override void Update() { }

	private static void WorkerThreadMainLoop() { }

}

