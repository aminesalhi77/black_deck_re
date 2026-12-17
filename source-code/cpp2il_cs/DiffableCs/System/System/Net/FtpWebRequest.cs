namespace System.Net;

public sealed class FtpWebRequest : WebRequest
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<X509CertificateCollection> <>9__114_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal X509CertificateCollection <get_ClientCertificates>b__114_0() { }

	}

	[CompilerGenerated]
	private struct <CreateConnectionAsync>d__86 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public FtpWebRequest <>4__this; //Field offset: 0x28
		private TcpClient <client>5__2; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private enum RequestStage
	{
		CheckForError = 0,
		RequestStarted = 1,
		WriteReady = 2,
		ReadReady = 3,
		ReleaseConnection = 4,
	}

	private static readonly NetworkCredential s_defaultFtpNetworkCredential; //Field offset: 0x0
	private const int s_DefaultTimeout = 100000; //Field offset: 0x0
	private static readonly Queue s_DefaultTimerQueue; //Field offset: 0x8
	private object _syncObject; //Field offset: 0x38
	private ICredentials _authInfo; //Field offset: 0x40
	private readonly Uri _uri; //Field offset: 0x48
	private FtpMethodInfo _methodInfo; //Field offset: 0x50
	private string _renameTo; //Field offset: 0x58
	private bool _getRequestStreamStarted; //Field offset: 0x60
	private bool _getResponseStarted; //Field offset: 0x61
	private DateTime _startTime; //Field offset: 0x68
	private int _timeout; //Field offset: 0x70
	private int _remainingTimeout; //Field offset: 0x74
	private long _contentLength; //Field offset: 0x78
	private long _contentOffset; //Field offset: 0x80
	private X509CertificateCollection _clientCertificates; //Field offset: 0x88
	private bool _passive; //Field offset: 0x90
	private bool _binary; //Field offset: 0x91
	private string _connectionGroupName; //Field offset: 0x98
	private ServicePoint _servicePoint; //Field offset: 0xA0
	private bool _async; //Field offset: 0xA8
	private bool _aborted; //Field offset: 0xA9
	private bool _timedOut; //Field offset: 0xAA
	private Exception _exception; //Field offset: 0xB0
	private Queue _timerQueue; //Field offset: 0xB8
	private Callback _timerCallback; //Field offset: 0xC0
	private bool _enableSsl; //Field offset: 0xC8
	private FtpControlStream _connection; //Field offset: 0xD0
	private Stream _stream; //Field offset: 0xD8
	private RequestStage _requestStage; //Field offset: 0xE0
	private bool _onceFailed; //Field offset: 0xE4
	private WebHeaderCollection _ftpRequestHeaders; //Field offset: 0xE8
	private FtpWebResponse _ftpWebResponse; //Field offset: 0xF0
	private int _readWriteTimeout; //Field offset: 0xF8
	private ContextAwareResult _writeAsyncResult; //Field offset: 0x100
	private LazyAsyncResult _readAsyncResult; //Field offset: 0x108
	private LazyAsyncResult _requestCompleteAsyncResult; //Field offset: 0x110

	internal bool Aborted
	{
		internal get { } //Length: 8
	}

	public virtual RequestCachePolicy CachePolicy
	{
		 get { } //Length: 76
		 set { } //Length: 100
	}

	public X509CertificateCollection ClientCertificates
	{
		 get { } //Length: 252
		 set { } //Length: 92
	}

	public virtual string ConnectionGroupName
	{
		 get { } //Length: 8
		 set { } //Length: 104
	}

	public virtual long ContentLength
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public long ContentOffset
	{
		 get { } //Length: 8
		 set { } //Length: 160
	}

	public virtual string ContentType
	{
		 get { } //Length: 40
		 set { } //Length: 40
	}

	public virtual ICredentials Credentials
	{
		 get { } //Length: 8
		 set { } //Length: 332
	}

	public static RequestCachePolicy DefaultCachePolicy
	{
		 get { } //Length: 80
		 set { } //Length: 4
	}

	public bool EnableSsl
	{
		 get { } //Length: 8
		 set { } //Length: 108
	}

	public virtual WebHeaderCollection Headers
	{
		 get { } //Length: 112
		 set { } //Length: 8
	}

	private bool InUse
	{
		private get { } //Length: 24
	}

	public bool KeepAlive
	{
		 get { } //Length: 8
		 set { } //Length: 100
	}

	public virtual string Method
	{
		 get { } //Length: 28
		 set { } //Length: 428
	}

	internal FtpMethodInfo MethodInfo
	{
		internal get { } //Length: 8
	}

	public virtual bool PreAuthenticate
	{
		 get { } //Length: 40
		 set { } //Length: 40
	}

	public virtual IWebProxy Proxy
	{
		 get { } //Length: 8
		 set { } //Length: 100
	}

	public int ReadWriteTimeout
	{
		 get { } //Length: 8
		 set { } //Length: 192
	}

	internal int RemainingTimeout
	{
		internal get { } //Length: 8
	}

	public string RenameTo
	{
		 get { } //Length: 8
		 set { } //Length: 216
	}

	public virtual Uri RequestUri
	{
		 get { } //Length: 8
	}

	public ServicePoint ServicePoint
	{
		 get { } //Length: 128
	}

	public virtual int Timeout
	{
		 get { } //Length: 8
		 set { } //Length: 224
	}

	private Queue TimerQueue
	{
		private get { } //Length: 128
	}

	public bool UseBinary
	{
		 get { } //Length: 8
		 set { } //Length: 108
	}

	public virtual bool UseDefaultCredentials
	{
		 get { } //Length: 40
		 set { } //Length: 40
	}

	public bool UsePassive
	{
		 get { } //Length: 8
		 set { } //Length: 108
	}

	private static FtpWebRequest() { }

	internal FtpWebRequest() { }

	internal FtpWebRequest(Uri uri) { }

	public virtual void Abort() { }

	private void AsyncRequestCallback(object obj) { }

	private bool AttemptedRecovery(Exception e) { }

	public virtual IAsyncResult BeginGetRequestStream(AsyncCallback callback, object state) { }

	public virtual IAsyncResult BeginGetResponse(AsyncCallback callback, object state) { }

	private void CheckError() { }

	private FtpControlStream CreateConnection() { }

	[AsyncStateMachine(typeof(<CreateConnectionAsync>d__86))]
	private void CreateConnectionAsync() { }

	internal void DataStreamClosed(CloseExState closeState) { }

	public virtual Stream EndGetRequestStream(IAsyncResult asyncResult) { }

	public virtual WebResponse EndGetResponse(IAsyncResult asyncResult) { }

	private void EnsureFtpWebResponse(Exception exception) { }

	private RequestStage FinishRequestStage(RequestStage stage) { }

	internal bool get_Aborted() { }

	public virtual RequestCachePolicy get_CachePolicy() { }

	public X509CertificateCollection get_ClientCertificates() { }

	public virtual string get_ConnectionGroupName() { }

	public virtual long get_ContentLength() { }

	public long get_ContentOffset() { }

	public virtual string get_ContentType() { }

	public virtual ICredentials get_Credentials() { }

	public static RequestCachePolicy get_DefaultCachePolicy() { }

	public bool get_EnableSsl() { }

	public virtual WebHeaderCollection get_Headers() { }

	private bool get_InUse() { }

	public bool get_KeepAlive() { }

	public virtual string get_Method() { }

	internal FtpMethodInfo get_MethodInfo() { }

	public virtual bool get_PreAuthenticate() { }

	public virtual IWebProxy get_Proxy() { }

	public int get_ReadWriteTimeout() { }

	internal int get_RemainingTimeout() { }

	public string get_RenameTo() { }

	public virtual Uri get_RequestUri() { }

	public ServicePoint get_ServicePoint() { }

	public virtual int get_Timeout() { }

	private Queue get_TimerQueue() { }

	public bool get_UseBinary() { }

	public virtual bool get_UseDefaultCredentials() { }

	public bool get_UsePassive() { }

	public virtual Stream GetRequestStream() { }

	public virtual WebResponse GetResponse() { }

	internal void RequestCallback(object obj) { }

	public virtual void set_CachePolicy(RequestCachePolicy value) { }

	public void set_ClientCertificates(X509CertificateCollection value) { }

	public virtual void set_ConnectionGroupName(string value) { }

	public virtual void set_ContentLength(long value) { }

	public void set_ContentOffset(long value) { }

	public virtual void set_ContentType(string value) { }

	public virtual void set_Credentials(ICredentials value) { }

	public static void set_DefaultCachePolicy(RequestCachePolicy value) { }

	public void set_EnableSsl(bool value) { }

	public virtual void set_Headers(WebHeaderCollection value) { }

	public void set_KeepAlive(bool value) { }

	public virtual void set_Method(string value) { }

	public virtual void set_PreAuthenticate(bool value) { }

	public virtual void set_Proxy(IWebProxy value) { }

	public void set_ReadWriteTimeout(int value) { }

	public void set_RenameTo(string value) { }

	public virtual void set_Timeout(int value) { }

	public void set_UseBinary(bool value) { }

	public virtual void set_UseDefaultCredentials(bool value) { }

	public void set_UsePassive(bool value) { }

	private void SetException(Exception exception) { }

	private void SubmitRequest(bool isAsync) { }

	private void SyncRequestCallback(object obj) { }

	private Stream TimedSubmitRequestHelper(bool isAsync) { }

	private void TimerCallback(Timer timer, int timeNoticed, object context) { }

	private Exception TranslateConnectException(Exception e) { }

}

