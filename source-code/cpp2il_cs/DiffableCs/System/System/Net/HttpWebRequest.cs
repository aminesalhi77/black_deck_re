namespace System.Net;

public class HttpWebRequest : WebRequest, ISerializable
{
	[CompilerGenerated]
	private struct <<GetRewriteHandler>b__271_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<BufferOffsetSize> <>t__builder; //Field offset: 0x8
		public HttpWebRequest <>4__this; //Field offset: 0x20
		private MemoryStream <ms>5__2; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <>c__241
	{
		public static readonly <>c__241<T> <>9; //Field offset: 0x0
		public static Func<Task`1<T>, Nullable`1<Int32>> <>9__241_0; //Field offset: 0x0

		private static <>c__241`1() { }

		public <>c__241`1() { }

		internal Nullable<Int32> <RunWithTimeoutWorker>b__241_0(Task<T> t) { }

	}

	[CompilerGenerated]
	private struct <GetResponseFromData>d__244 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"response", "redirect", "mustReadAll", "writeBuffer", "ntlm"})]
		public AsyncTaskMethodBuilder<ValueTuple`5<HttpWebResponse, Boolean, Boolean, BufferOffsetSize, WebOperation>> <>t__builder; //Field offset: 0x8
		public HttpWebRequest <>4__this; //Field offset: 0x20
		public WebResponseStream stream; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private HttpWebResponse <response>5__2; //Field offset: 0x38
		private WebException <throwMe>5__3; //Field offset: 0x40
		private bool <redirect>5__4; //Field offset: 0x48
		private bool <mustReadAll>5__5; //Field offset: 0x49
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x50
		private ConfiguredTaskAwaiter<BufferOffsetSize> <>u__2; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <MyGetResponseAsync>d__243 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<HttpWebResponse> <>t__builder; //Field offset: 0x8
		public HttpWebRequest <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private WebCompletionSource <completion>5__2; //Field offset: 0x30
		private WebOperation <operation>5__3; //Field offset: 0x38
		private WebException <throwMe>5__4; //Field offset: 0x40
		private HttpWebResponse <response>5__5; //Field offset: 0x48
		private WebResponseStream <stream>5__6; //Field offset: 0x50
		private bool <redirect>5__7; //Field offset: 0x58
		private bool <mustReadAll>5__8; //Field offset: 0x59
		private WebOperation <ntlm>5__9; //Field offset: 0x60
		private BufferOffsetSize <writeBuffer>5__10; //Field offset: 0x68
		private ConfiguredTaskAwaiter<WebRequestStream> <>u__1; //Field offset: 0x70
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x80
		private TaskAwaiter<WebResponseStream> <>u__3; //Field offset: 0x90
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"response", "redirect", "mustReadAll", "writeBuffer", "ntlm"})]
		private ConfiguredTaskAwaiter<ValueTuple<HttpWebResponse, Boolean, Boolean, BufferOffsetSize, WebOperation>> <>u__4; //Field offset: 0x98

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RunWithTimeoutWorker>d__241 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		public Task<T> workerTask; //Field offset: 0x0
		public int timeout; //Field offset: 0x0
		public CancellationTokenSource cts; //Field offset: 0x0
		public Action abort; //Field offset: 0x0
		public Func<Boolean> aborted; //Field offset: 0x0
		private ConfiguredTaskAwaiter<Boolean> <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct AuthorizationState
	{
		private readonly HttpWebRequest request; //Field offset: 0x0
		private readonly bool isProxy; //Field offset: 0x8
		private bool isCompleted; //Field offset: 0x9
		private NtlmAuthState ntlm_auth_state; //Field offset: 0xC

		public bool IsCompleted
		{
			 get { } //Length: 8
		}

		public bool IsNtlmAuthenticated
		{
			 get { } //Length: 32
		}

		public NtlmAuthState NtlmAuthState
		{
			 get { } //Length: 8
		}

		public AuthorizationState(HttpWebRequest request, bool isProxy) { }

		public bool CheckAuthorization(WebResponse response, HttpStatusCode code) { }

		public bool get_IsCompleted() { }

		public bool get_IsNtlmAuthenticated() { }

		public NtlmAuthState get_NtlmAuthState() { }

		public void Reset() { }

		public virtual string ToString() { }

	}

	private enum NtlmAuthState
	{
		None = 0,
		Challenge = 1,
		Response = 2,
	}

	private static int defaultMaxResponseHeadersLength; //Field offset: 0x0
	private static int defaultMaximumErrorResponseLength; //Field offset: 0x4
	private static RequestCachePolicy defaultCachePolicy; //Field offset: 0x8
	private Uri requestUri; //Field offset: 0x38
	private Uri actualUri; //Field offset: 0x40
	private bool hostChanged; //Field offset: 0x48
	private bool allowAutoRedirect; //Field offset: 0x49
	private bool allowBuffering; //Field offset: 0x4A
	private bool allowReadStreamBuffering; //Field offset: 0x4B
	private X509CertificateCollection certificates; //Field offset: 0x50
	private string connectionGroup; //Field offset: 0x58
	private bool haveContentLength; //Field offset: 0x60
	private long contentLength; //Field offset: 0x68
	private HttpContinueDelegate continueDelegate; //Field offset: 0x70
	private CookieContainer cookieContainer; //Field offset: 0x78
	private ICredentials credentials; //Field offset: 0x80
	private bool haveResponse; //Field offset: 0x88
	private bool requestSent; //Field offset: 0x89
	private WebHeaderCollection webHeaders; //Field offset: 0x90
	private bool keepAlive; //Field offset: 0x98
	private int maxAutoRedirect; //Field offset: 0x9C
	private string mediaType; //Field offset: 0xA0
	private string method; //Field offset: 0xA8
	private string initialMethod; //Field offset: 0xB0
	private bool pipelined; //Field offset: 0xB8
	private bool preAuthenticate; //Field offset: 0xB9
	private bool usedPreAuth; //Field offset: 0xBA
	private Version version; //Field offset: 0xC0
	private bool force_version; //Field offset: 0xC8
	private Version actualVersion; //Field offset: 0xD0
	private IWebProxy proxy; //Field offset: 0xD8
	private bool sendChunked; //Field offset: 0xE0
	private ServicePoint servicePoint; //Field offset: 0xE8
	private int timeout; //Field offset: 0xF0
	private int continueTimeout; //Field offset: 0xF4
	private WebRequestStream writeStream; //Field offset: 0xF8
	private HttpWebResponse webResponse; //Field offset: 0x100
	private WebCompletionSource responseTask; //Field offset: 0x108
	private WebOperation currentOperation; //Field offset: 0x110
	private int aborted; //Field offset: 0x118
	private bool gotRequestStream; //Field offset: 0x11C
	private int redirects; //Field offset: 0x120
	private bool expectContinue; //Field offset: 0x124
	private bool getResponseCalled; //Field offset: 0x125
	private object locker; //Field offset: 0x128
	private bool finished_reading; //Field offset: 0x130
	private DecompressionMethods auto_decomp; //Field offset: 0x134
	private int maxResponseHeadersLength; //Field offset: 0x138
	private int readWriteTimeout; //Field offset: 0x13C
	private MobileTlsProvider tlsProvider; //Field offset: 0x140
	private MonoTlsSettings tlsSettings; //Field offset: 0x148
	private ServerCertValidationCallback certValidationCallback; //Field offset: 0x150
	private bool hostHasPort; //Field offset: 0x158
	private Uri hostUri; //Field offset: 0x160
	private AuthorizationState auth_state; //Field offset: 0x168
	private AuthorizationState proxy_auth_state; //Field offset: 0x178
	internal Func<Stream, Task> ResendContentFactory; //Field offset: 0x188
	internal readonly int ID; //Field offset: 0x190
	[CompilerGenerated]
	private bool <ThrowOnError>k__BackingField; //Field offset: 0x194
	private bool unsafe_auth_blah; //Field offset: 0x195
	[CompilerGenerated]
	private bool <ReuseConnection>k__BackingField; //Field offset: 0x196

	internal bool Aborted
	{
		internal get { } //Length: 40
	}

	public string Accept
	{
		 get { } //Length: 84
		 set { } //Length: 96
	}

	public internal Uri Address
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public override bool AllowAutoRedirect
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public override bool AllowReadStreamBuffering
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public override bool AllowWriteStreamBuffering
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	internal Uri AuthUri
	{
		internal get { } //Length: 8
	}

	public DecompressionMethods AutomaticDecompression
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	public X509CertificateCollection ClientCertificates
	{
		 get { } //Length: 112
		 set { } //Length: 92
	}

	public string Connection
	{
		 get { } //Length: 84
		 set { } //Length: 396
	}

	public virtual string ConnectionGroupName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public virtual long ContentLength
	{
		 get { } //Length: 8
		 set { } //Length: 140
	}

	public virtual string ContentType
	{
		 get { } //Length: 84
		 set { } //Length: 88
	}

	public HttpContinueDelegate ContinueDelegate
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[MonoTODO]
	public int ContinueTimeout
	{
		 get { } //Length: 8
		 set { } //Length: 136
	}

	public override CookieContainer CookieContainer
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public virtual ICredentials Credentials
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DateTime Date
	{
		 get { } //Length: 280
		 set { } //Length: 88
	}

	[MonoTODO]
	public static int DefaultMaximumErrorResponseLength
	{
		 get { } //Length: 88
		 set { } //Length: 92
	}

	[MonoTODO("Use this")]
	public static int DefaultMaximumResponseHeadersLength
	{
		 get { } //Length: 88
		 set { } //Length: 92
	}

	public string Expect
	{
		 get { } //Length: 84
		 set { } //Length: 296
	}

	internal bool ExpectContinue
	{
		internal get { } //Length: 8
		internal set { } //Length: 12
	}

	internal bool FinishedReading
	{
		internal get { } //Length: 8
		internal set { } //Length: 12
	}

	internal bool GotRequestStream
	{
		internal get { } //Length: 8
	}

	public override bool HaveResponse
	{
		 get { } //Length: 8
	}

	public virtual WebHeaderCollection Headers
	{
		 get { } //Length: 8
		 set { } //Length: 268
	}

	public string Host
	{
		 get { } //Length: 264
		 set { } //Length: 372
	}

	public DateTime IfModifiedSince
	{
		 get { } //Length: 320
		 set { } //Length: 212
	}

	internal bool InternalAllowBuffering
	{
		internal get { } //Length: 20
	}

	internal long InternalContentLength
	{
		internal set { } //Length: 8
	}

	public bool KeepAlive
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public int MaximumAutomaticRedirections
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[MonoTODO("Use this")]
	public int MaximumResponseHeadersLength
	{
		 get { } //Length: 8
		 set { } //Length: 136
	}

	public string MediaType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public virtual string Method
	{
		 get { } //Length: 8
		 set { } //Length: 588
	}

	private bool MethodWithBuffer
	{
		private get { } //Length: 252
	}

	public bool Pipelined
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public virtual bool PreAuthenticate
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public Version ProtocolVersion
	{
		 get { } //Length: 8
		 set { } //Length: 276
	}

	public virtual IWebProxy Proxy
	{
		 get { } //Length: 8
		 set { } //Length: 68
	}

	internal bool ProxyQuery
	{
		internal get { } //Length: 52
	}

	public int ReadWriteTimeout
	{
		 get { } //Length: 8
		 set { } //Length: 144
	}

	public string Referer
	{
		 get { } //Length: 84
		 set { } //Length: 156
	}

	public virtual Uri RequestUri
	{
		 get { } //Length: 8
	}

	internal bool ReuseConnection
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	public bool SendChunked
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	public RemoteCertificateValidationCallback ServerCertificateValidationCallback
	{
		 get { } //Length: 24
		 set { } //Length: 124
	}

	internal ServerCertValidationCallback ServerCertValidationCallback
	{
		internal get { } //Length: 8
	}

	public ServicePoint ServicePoint
	{
		 get { } //Length: 4
	}

	internal ServicePoint ServicePointNoLock
	{
		internal get { } //Length: 8
	}

	public override bool SupportsCookieContainer
	{
		 get { } //Length: 8
	}

	internal bool ThrowOnError
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	public virtual int Timeout
	{
		 get { } //Length: 8
		 set { } //Length: 96
	}

	internal MobileTlsProvider TlsProvider
	{
		internal get { } //Length: 8
	}

	internal MonoTlsSettings TlsSettings
	{
		internal get { } //Length: 8
	}

	public string TransferEncoding
	{
		 get { } //Length: 84
		 set { } //Length: 412
	}

	public bool UnsafeAuthenticatedConnectionSharing
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public virtual bool UseDefaultCredentials
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public string UserAgent
	{
		 get { } //Length: 84
		 set { } //Length: 92
	}

	private static HttpWebRequest() { }

	[Obsolete("Serialization is obsoleted for this type.  http://go.microsoft.com/fwlink/?linkid=14202")]
	protected HttpWebRequest(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", True)]
	public HttpWebRequest() { }

	public HttpWebRequest(Uri uri) { }

	internal HttpWebRequest(Uri uri, MobileTlsProvider tlsProvider, MonoTlsSettings settings = null) { }

	[AsyncStateMachine(typeof(<<GetRewriteHandler>b__271_0>d))]
	[CompilerGenerated]
	private Task<BufferOffsetSize> <GetRewriteHandler>b__271_0() { }

	[CompilerGenerated]
	private bool <RunWithTimeout>b__242_0() { }

	public virtual void Abort() { }

	public void AddRange(string rangeSpecifier, int range) { }

	public void AddRange(long from, long to) { }

	public void AddRange(int from, int to) { }

	public void AddRange(string rangeSpecifier, long range) { }

	public void AddRange(int range) { }

	public void AddRange(string rangeSpecifier, long from, long to) { }

	public void AddRange(long range) { }

	public void AddRange(string rangeSpecifier, int from, int to) { }

	public virtual IAsyncResult BeginGetRequestStream(AsyncCallback callback, object state) { }

	public virtual IAsyncResult BeginGetResponse(AsyncCallback callback, object state) { }

	private bool CheckAuthorization(WebResponse response, HttpStatusCode code) { }

	private ValueTuple<Boolean, Boolean, Task`1<BufferOffsetSize>, WebException> CheckFinalStatus(HttpWebResponse response) { }

	private void CheckRequestStarted() { }

	internal static WebException CreateRequestAbortedException() { }

	internal void DoContinueDelegate(int statusCode, WebHeaderCollection headers) { }

	private void DoPreAuthenticate() { }

	public Stream EndGetRequestStream(IAsyncResult asyncResult, out TransportContext context) { }

	public virtual Stream EndGetRequestStream(IAsyncResult asyncResult) { }

	public virtual WebResponse EndGetResponse(IAsyncResult asyncResult) { }

	internal static Exception FlattenException(Exception e) { }

	internal static StringBuilder GenerateConnectionGroup(string connectionGroupName, bool unsafeConnectionGroup, bool isInternalGroup) { }

	internal bool get_Aborted() { }

	public string get_Accept() { }

	public Uri get_Address() { }

	public override bool get_AllowAutoRedirect() { }

	public override bool get_AllowReadStreamBuffering() { }

	public override bool get_AllowWriteStreamBuffering() { }

	internal Uri get_AuthUri() { }

	public DecompressionMethods get_AutomaticDecompression() { }

	public X509CertificateCollection get_ClientCertificates() { }

	public string get_Connection() { }

	public virtual string get_ConnectionGroupName() { }

	public virtual long get_ContentLength() { }

	public virtual string get_ContentType() { }

	public HttpContinueDelegate get_ContinueDelegate() { }

	public int get_ContinueTimeout() { }

	public override CookieContainer get_CookieContainer() { }

	public virtual ICredentials get_Credentials() { }

	public DateTime get_Date() { }

	public static int get_DefaultMaximumErrorResponseLength() { }

	public static int get_DefaultMaximumResponseHeadersLength() { }

	public string get_Expect() { }

	internal bool get_ExpectContinue() { }

	internal bool get_FinishedReading() { }

	internal bool get_GotRequestStream() { }

	public override bool get_HaveResponse() { }

	public virtual WebHeaderCollection get_Headers() { }

	public string get_Host() { }

	public DateTime get_IfModifiedSince() { }

	internal bool get_InternalAllowBuffering() { }

	public bool get_KeepAlive() { }

	public int get_MaximumAutomaticRedirections() { }

	public int get_MaximumResponseHeadersLength() { }

	public string get_MediaType() { }

	public virtual string get_Method() { }

	private bool get_MethodWithBuffer() { }

	public bool get_Pipelined() { }

	public virtual bool get_PreAuthenticate() { }

	public Version get_ProtocolVersion() { }

	public virtual IWebProxy get_Proxy() { }

	internal bool get_ProxyQuery() { }

	public int get_ReadWriteTimeout() { }

	public string get_Referer() { }

	public virtual Uri get_RequestUri() { }

	[CompilerGenerated]
	internal bool get_ReuseConnection() { }

	public bool get_SendChunked() { }

	public RemoteCertificateValidationCallback get_ServerCertificateValidationCallback() { }

	internal ServerCertValidationCallback get_ServerCertValidationCallback() { }

	public ServicePoint get_ServicePoint() { }

	internal ServicePoint get_ServicePointNoLock() { }

	public override bool get_SupportsCookieContainer() { }

	[CompilerGenerated]
	internal bool get_ThrowOnError() { }

	public virtual int get_Timeout() { }

	internal MobileTlsProvider get_TlsProvider() { }

	internal MonoTlsSettings get_TlsSettings() { }

	public string get_TransferEncoding() { }

	public bool get_UnsafeAuthenticatedConnectionSharing() { }

	public virtual bool get_UseDefaultCredentials() { }

	public string get_UserAgent() { }

	private string GetHeaders() { }

	private static Exception GetMustImplement() { }

	protected virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	internal Byte[] GetRequestHeaders() { }

	public virtual Stream GetRequestStream() { }

	[MonoTODO]
	public Stream GetRequestStream(out TransportContext context) { }

	public virtual Task<Stream> GetRequestStreamAsync() { }

	public virtual WebResponse GetResponse() { }

	[AsyncStateMachine(typeof(<GetResponseFromData>d__244))]
	private Task<ValueTuple`5<HttpWebResponse, Boolean, Boolean, BufferOffsetSize, WebOperation>> GetResponseFromData(WebResponseStream stream, CancellationToken cancellationToken) { }

	private ValueTuple<Task`1<BufferOffsetSize>, WebException> GetRewriteHandler(HttpWebResponse response, bool redirect) { }

	internal ServicePoint GetServicePoint() { }

	private WebException GetWebException(Exception e) { }

	private static WebException GetWebException(Exception e, bool aborted) { }

	private ValueTuple<WebOperation, Boolean> HandleNtlmAuth(WebResponseStream stream, HttpWebResponse response, BufferOffsetSize writeBuffer, CancellationToken cancellationToken) { }

	private Task<Stream> MyGetRequestStreamAsync(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<MyGetResponseAsync>d__243))]
	private Task<HttpWebResponse> MyGetResponseAsync(CancellationToken cancellationToken) { }

	private bool Redirect(HttpStatusCode code, WebResponse response) { }

	private void ResetAuthorization() { }

	private void RewriteRedirectToGet() { }

	private Task<T> RunWithTimeout(Func<CancellationToken, Task`1<T>> func) { }

	internal static Task<T> RunWithTimeout(Func<CancellationToken, Task`1<T>> func, int timeout, Action abort, Func<Boolean> aborted, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<RunWithTimeoutWorker>d__241`1))]
	private static Task<T> RunWithTimeoutWorker(Task<T> workerTask, int timeout, Action abort, Func<Boolean> aborted, CancellationTokenSource cts) { }

	private WebOperation SendRequest(bool redirecting, BufferOffsetSize writeBuffer, CancellationToken cancellationToken) { }

	public void set_Accept(string value) { }

	internal void set_Address(Uri value) { }

	public override void set_AllowAutoRedirect(bool value) { }

	public override void set_AllowReadStreamBuffering(bool value) { }

	public override void set_AllowWriteStreamBuffering(bool value) { }

	public void set_AutomaticDecompression(DecompressionMethods value) { }

	public void set_ClientCertificates(X509CertificateCollection value) { }

	public void set_Connection(string value) { }

	public virtual void set_ConnectionGroupName(string value) { }

	public virtual void set_ContentLength(long value) { }

	public virtual void set_ContentType(string value) { }

	public void set_ContinueDelegate(HttpContinueDelegate value) { }

	public void set_ContinueTimeout(int value) { }

	public override void set_CookieContainer(CookieContainer value) { }

	public virtual void set_Credentials(ICredentials value) { }

	public void set_Date(DateTime value) { }

	public static void set_DefaultMaximumErrorResponseLength(int value) { }

	public static void set_DefaultMaximumResponseHeadersLength(int value) { }

	public void set_Expect(string value) { }

	internal void set_ExpectContinue(bool value) { }

	internal void set_FinishedReading(bool value) { }

	public virtual void set_Headers(WebHeaderCollection value) { }

	public void set_Host(string value) { }

	public void set_IfModifiedSince(DateTime value) { }

	internal void set_InternalContentLength(long value) { }

	public void set_KeepAlive(bool value) { }

	public void set_MaximumAutomaticRedirections(int value) { }

	public void set_MaximumResponseHeadersLength(int value) { }

	public void set_MediaType(string value) { }

	public virtual void set_Method(string value) { }

	public void set_Pipelined(bool value) { }

	public virtual void set_PreAuthenticate(bool value) { }

	public void set_ProtocolVersion(Version value) { }

	public virtual void set_Proxy(IWebProxy value) { }

	public void set_ReadWriteTimeout(int value) { }

	public void set_Referer(string value) { }

	[CompilerGenerated]
	internal void set_ReuseConnection(bool value) { }

	public void set_SendChunked(bool value) { }

	public void set_ServerCertificateValidationCallback(RemoteCertificateValidationCallback value) { }

	[CompilerGenerated]
	internal void set_ThrowOnError(bool value) { }

	public virtual void set_Timeout(int value) { }

	public void set_TransferEncoding(string value) { }

	public void set_UnsafeAuthenticatedConnectionSharing(bool value) { }

	public virtual void set_UseDefaultCredentials(bool value) { }

	public void set_UserAgent(string value) { }

	private void SetDateHeaderHelper(string headerName, DateTime dateTime) { }

	private void SetSpecialHeaders(string HeaderName, string value) { }

	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	private bool TryGetHostUri(string hostName, out Uri hostUri) { }

}

