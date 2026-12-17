using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net.Cache;
using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Mono.Net.Security;
using Mono.Security.Interface;

namespace System.Net;

[Serializable]
public class HttpWebRequest : WebRequest, ISerializable
{
	private enum NtlmAuthState
	{
		None = 0,
		Challenge = 1,
		Response = 2
	}

	private struct AuthorizationState
	{
		private readonly HttpWebRequest request = null;

		private readonly bool isProxy = false;

		private bool isCompleted = false;

		private NtlmAuthState ntlm_auth_state = NtlmAuthState.None;

		public bool IsCompleted => false;

		public NtlmAuthState NtlmAuthState => NtlmAuthState.None;

		public bool IsNtlmAuthenticated => false;

		public AuthorizationState(HttpWebRequest request, bool isProxy)
		{
		}

		public bool CheckAuthorization(WebResponse response, HttpStatusCode code)
		{
			return false;
		}

		public void Reset()
		{
		}

		public override string ToString()
		{
			return null;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CRunWithTimeoutWorker_003Ed__241<T> : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

		public Task<T> workerTask;

		public int timeout;

		public CancellationTokenSource cts;

		public Action abort;

		public Func<bool> aborted;

		private ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CMyGetResponseAsync_003Ed__243 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<HttpWebResponse> _003C_003Et__builder;

		public HttpWebRequest _003C_003E4__this;

		public CancellationToken cancellationToken;

		private WebCompletionSource _003Ccompletion_003E5__2;

		private WebOperation _003Coperation_003E5__3;

		private WebException _003CthrowMe_003E5__4;

		private HttpWebResponse _003Cresponse_003E5__5;

		private WebResponseStream _003Cstream_003E5__6;

		private bool _003Credirect_003E5__7;

		private bool _003CmustReadAll_003E5__8;

		private WebOperation _003Cntlm_003E5__9;

		private BufferOffsetSize _003CwriteBuffer_003E5__10;

		private ConfiguredTaskAwaitable<WebRequestStream>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

		private TaskAwaiter<WebResponseStream> _003C_003Eu__3;

		private ConfiguredTaskAwaitable<(HttpWebResponse response, bool redirect, bool mustReadAll, BufferOffsetSize writeBuffer, WebOperation ntlm)>.ConfiguredTaskAwaiter _003C_003Eu__4;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CGetResponseFromData_003Ed__244 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<(HttpWebResponse response, bool redirect, bool mustReadAll, BufferOffsetSize writeBuffer, WebOperation ntlm)> _003C_003Et__builder;

		public HttpWebRequest _003C_003E4__this;

		public WebResponseStream stream;

		public CancellationToken cancellationToken;

		private HttpWebResponse _003Cresponse_003E5__2;

		private WebException _003CthrowMe_003E5__3;

		private bool _003Credirect_003E5__4;

		private bool _003CmustReadAll_003E5__5;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<BufferOffsetSize>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private Uri requestUri;

	private Uri actualUri;

	private bool hostChanged;

	private bool allowAutoRedirect;

	private bool allowBuffering;

	private bool allowReadStreamBuffering;

	private X509CertificateCollection certificates;

	private string connectionGroup;

	private bool haveContentLength;

	private long contentLength;

	private HttpContinueDelegate continueDelegate;

	private CookieContainer cookieContainer;

	private ICredentials credentials;

	private bool haveResponse;

	private bool requestSent;

	private WebHeaderCollection webHeaders;

	private bool keepAlive;

	private int maxAutoRedirect;

	private string mediaType;

	private string method;

	private string initialMethod;

	private bool pipelined;

	private bool preAuthenticate;

	private bool usedPreAuth;

	private Version version;

	private bool force_version;

	private Version actualVersion;

	private IWebProxy proxy;

	private bool sendChunked;

	private ServicePoint servicePoint;

	private int timeout;

	private int continueTimeout;

	private WebRequestStream writeStream;

	private HttpWebResponse webResponse;

	private WebCompletionSource responseTask;

	private WebOperation currentOperation;

	private int aborted;

	private bool gotRequestStream;

	private int redirects;

	private bool expectContinue;

	private bool getResponseCalled;

	private object locker;

	private bool finished_reading;

	private DecompressionMethods auto_decomp;

	private int maxResponseHeadersLength;

	private static int defaultMaxResponseHeadersLength;

	private static int defaultMaximumErrorResponseLength;

	private static RequestCachePolicy defaultCachePolicy;

	private int readWriteTimeout;

	private MobileTlsProvider tlsProvider;

	private MonoTlsSettings tlsSettings;

	private ServerCertValidationCallback certValidationCallback;

	private bool hostHasPort;

	private Uri hostUri;

	private AuthorizationState auth_state;

	private AuthorizationState proxy_auth_state;

	[NonSerialized]
	internal Func<Stream, Task> ResendContentFactory;

	internal readonly int ID;

	private bool unsafe_auth_blah;

	public string Accept
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Uri Address
	{
		get
		{
			return null;
		}
		internal set
		{
		}
	}

	public virtual bool AllowAutoRedirect
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public virtual bool AllowWriteStreamBuffering
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public virtual bool AllowReadStreamBuffering
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public DecompressionMethods AutomaticDecompression
	{
		get
		{
			return DecompressionMethods.None;
		}
		set
		{
		}
	}

	internal bool InternalAllowBuffering => false;

	private bool MethodWithBuffer => false;

	internal MobileTlsProvider TlsProvider => null;

	internal MonoTlsSettings TlsSettings => null;

	public X509CertificateCollection ClientCertificates
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string Connection
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override string ConnectionGroupName
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override long ContentLength
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	internal long InternalContentLength
	{
		set
		{
		}
	}

	internal bool ThrowOnError { get; set; }

	public override string ContentType
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public HttpContinueDelegate ContinueDelegate
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual CookieContainer CookieContainer
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override ICredentials Credentials
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public DateTime Date
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	[System.MonoTODO]
	public static int DefaultMaximumErrorResponseLength
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public string Expect
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual bool HaveResponse => false;

	public override WebHeaderCollection Headers
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string Host
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public DateTime IfModifiedSince
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public bool KeepAlive
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int MaximumAutomaticRedirections
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[System.MonoTODO("Use this")]
	public int MaximumResponseHeadersLength
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[System.MonoTODO("Use this")]
	public static int DefaultMaximumResponseHeadersLength
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int ReadWriteTimeout
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[System.MonoTODO]
	public int ContinueTimeout
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public string MediaType
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override string Method
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool Pipelined
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override bool PreAuthenticate
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public Version ProtocolVersion
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override IWebProxy Proxy
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string Referer
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override Uri RequestUri => null;

	public bool SendChunked
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public ServicePoint ServicePoint => null;

	internal ServicePoint ServicePointNoLock => null;

	public virtual bool SupportsCookieContainer => false;

	public override int Timeout
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public string TransferEncoding
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override bool UseDefaultCredentials
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public string UserAgent
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool UnsafeAuthenticatedConnectionSharing
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	internal bool GotRequestStream => false;

	internal bool ExpectContinue
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	internal Uri AuthUri => null;

	internal bool ProxyQuery => false;

	internal ServerCertValidationCallback ServerCertValidationCallback => null;

	public RemoteCertificateValidationCallback ServerCertificateValidationCallback
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal bool FinishedReading
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	internal bool Aborted => false;

	internal bool ReuseConnection { get; set; }

	static HttpWebRequest()
	{
	}

	public HttpWebRequest(Uri uri)
	{
	}

	internal HttpWebRequest(Uri uri, MobileTlsProvider tlsProvider, MonoTlsSettings settings = null)
	{
	}

	[Obsolete("Serialization is obsoleted for this type.  http://go.microsoft.com/fwlink/?linkid=14202")]
	protected HttpWebRequest(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	private void ResetAuthorization()
	{
	}

	private void SetSpecialHeaders(string HeaderName, string value)
	{
	}

	private static Exception GetMustImplement()
	{
		return null;
	}

	private void SetDateHeaderHelper(string headerName, DateTime dateTime)
	{
	}

	private bool TryGetHostUri(string hostName, out Uri hostUri)
	{
		hostUri = null;
		return false;
	}

	internal ServicePoint GetServicePoint()
	{
		return null;
	}

	public void AddRange(int range)
	{
	}

	public void AddRange(int from, int to)
	{
	}

	public void AddRange(string rangeSpecifier, int range)
	{
	}

	public void AddRange(string rangeSpecifier, int from, int to)
	{
	}

	public void AddRange(long range)
	{
	}

	public void AddRange(long from, long to)
	{
	}

	public void AddRange(string rangeSpecifier, long range)
	{
	}

	public void AddRange(string rangeSpecifier, long from, long to)
	{
	}

	private WebOperation SendRequest(bool redirecting, BufferOffsetSize writeBuffer, CancellationToken cancellationToken)
	{
		return null;
	}

	private Task<Stream> MyGetRequestStreamAsync(CancellationToken cancellationToken)
	{
		return null;
	}

	public override IAsyncResult BeginGetRequestStream(AsyncCallback callback, object state)
	{
		return null;
	}

	public override Stream EndGetRequestStream(IAsyncResult asyncResult)
	{
		return null;
	}

	public override Stream GetRequestStream()
	{
		return null;
	}

	[System.MonoTODO]
	public Stream GetRequestStream(out TransportContext context)
	{
		context = null;
		return null;
	}

	public override Task<Stream> GetRequestStreamAsync()
	{
		return null;
	}

	internal static Task<T> RunWithTimeout<T>(Func<CancellationToken, Task<T>> func, int timeout, Action abort, Func<bool> aborted, CancellationToken cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CRunWithTimeoutWorker_003Ed__241<>))]
	private static Task<T> RunWithTimeoutWorker<T>(Task<T> workerTask, int timeout, Action abort, Func<bool> aborted, CancellationTokenSource cts)
	{
		return null;
	}

	private Task<T> RunWithTimeout<T>(Func<CancellationToken, Task<T>> func)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CMyGetResponseAsync_003Ed__243))]
	private Task<HttpWebResponse> MyGetResponseAsync(CancellationToken cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CGetResponseFromData_003Ed__244))]
	private Task<(HttpWebResponse, bool, bool, BufferOffsetSize, WebOperation)> GetResponseFromData(WebResponseStream stream, CancellationToken cancellationToken)
	{
		return null;
	}

	internal static Exception FlattenException(Exception e)
	{
		return null;
	}

	private WebException GetWebException(Exception e)
	{
		return null;
	}

	private static WebException GetWebException(Exception e, bool aborted)
	{
		return null;
	}

	internal static WebException CreateRequestAbortedException()
	{
		return null;
	}

	public override IAsyncResult BeginGetResponse(AsyncCallback callback, object state)
	{
		return null;
	}

	public override WebResponse EndGetResponse(IAsyncResult asyncResult)
	{
		return null;
	}

	public Stream EndGetRequestStream(IAsyncResult asyncResult, out TransportContext context)
	{
		context = null;
		return null;
	}

	public override WebResponse GetResponse()
	{
		return null;
	}

	public override void Abort()
	{
	}

	void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	protected override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	private void CheckRequestStarted()
	{
	}

	internal void DoContinueDelegate(int statusCode, WebHeaderCollection headers)
	{
	}

	private void RewriteRedirectToGet()
	{
	}

	private bool Redirect(HttpStatusCode code, WebResponse response)
	{
		return false;
	}

	private string GetHeaders()
	{
		return null;
	}

	private void DoPreAuthenticate()
	{
	}

	internal byte[] GetRequestHeaders()
	{
		return null;
	}

	private (WebOperation, bool) HandleNtlmAuth(WebResponseStream stream, HttpWebResponse response, BufferOffsetSize writeBuffer, CancellationToken cancellationToken)
	{
		return default;
	}

	private bool CheckAuthorization(WebResponse response, HttpStatusCode code)
	{
		return false;
	}

	private (Task<BufferOffsetSize>, WebException) GetRewriteHandler(HttpWebResponse response, bool redirect)
	{
		return default;
	}

	private (bool, bool, Task<BufferOffsetSize>, WebException) CheckFinalStatus(HttpWebResponse response)
	{
		return default;
	}

	internal static StringBuilder GenerateConnectionGroup(string connectionGroupName, bool unsafeConnectionGroup, bool isInternalGroup)
	{
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", true)]
	public HttpWebRequest()
	{
	}
}
