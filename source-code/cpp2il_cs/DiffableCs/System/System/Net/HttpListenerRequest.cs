namespace System.Net;

public sealed class HttpListenerRequest
{
	private class Context : TransportContext
	{

		public Context() { }

		public virtual ChannelBinding GetChannelBinding(ChannelBindingKind kind) { }

	}

	private sealed class GCCDelegate : MulticastDelegate
	{

		public GCCDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		public override X509Certificate2 EndInvoke(IAsyncResult result) { }

		public override X509Certificate2 Invoke() { }

	}

	private static Byte[] _100continue; //Field offset: 0x0
	private static Char[] separators; //Field offset: 0x8
	private String[] accept_types; //Field offset: 0x10
	private Encoding content_encoding; //Field offset: 0x18
	private long content_length; //Field offset: 0x20
	private bool cl_set; //Field offset: 0x28
	private CookieCollection cookies; //Field offset: 0x30
	private WebHeaderCollection headers; //Field offset: 0x38
	private string method; //Field offset: 0x40
	private Stream input_stream; //Field offset: 0x48
	private Version version; //Field offset: 0x50
	private NameValueCollection query_string; //Field offset: 0x58
	private string raw_url; //Field offset: 0x60
	private Uri url; //Field offset: 0x68
	private Uri referrer; //Field offset: 0x70
	private String[] user_languages; //Field offset: 0x78
	private HttpListenerContext context; //Field offset: 0x80
	private bool is_chunked; //Field offset: 0x88
	private bool ka_set; //Field offset: 0x89
	private bool keep_alive; //Field offset: 0x8A
	private GCCDelegate gcc_delegate; //Field offset: 0x90

	public String[] AcceptTypes
	{
		 get { } //Length: 8
	}

	public int ClientCertificateError
	{
		 get { } //Length: 148
	}

	public Encoding ContentEncoding
	{
		 get { } //Length: 48
	}

	public long ContentLength64
	{
		 get { } //Length: 24
	}

	public string ContentType
	{
		 get { } //Length: 84
	}

	public CookieCollection Cookies
	{
		 get { } //Length: 112
	}

	public bool HasEntityBody
	{
		 get { } //Length: 36
	}

	public NameValueCollection Headers
	{
		 get { } //Length: 8
	}

	public string HttpMethod
	{
		 get { } //Length: 8
	}

	public Stream InputStream
	{
		 get { } //Length: 188
	}

	[MonoTODO("Always returns false")]
	public bool IsAuthenticated
	{
		 get { } //Length: 8
	}

	public bool IsLocal
	{
		 get { } //Length: 72
	}

	public bool IsSecureConnection
	{
		 get { } //Length: 36
	}

	[MonoTODO]
	public bool IsWebSocketRequest
	{
		 get { } //Length: 8
	}

	public bool KeepAlive
	{
		 get { } //Length: 348
	}

	public IPEndPoint LocalEndPoint
	{
		 get { } //Length: 32
	}

	public Version ProtocolVersion
	{
		 get { } //Length: 8
	}

	public NameValueCollection QueryString
	{
		 get { } //Length: 8
	}

	public string RawUrl
	{
		 get { } //Length: 8
	}

	public IPEndPoint RemoteEndPoint
	{
		 get { } //Length: 32
	}

	[MonoTODO("Always returns Guid.Empty")]
	public Guid RequestTraceIdentifier
	{
		 get { } //Length: 72
	}

	[MonoTODO]
	public string ServiceName
	{
		 get { } //Length: 8
	}

	public TransportContext TransportContext
	{
		 get { } //Length: 84
	}

	public Uri Url
	{
		 get { } //Length: 8
	}

	public Uri UrlReferrer
	{
		 get { } //Length: 8
	}

	public string UserAgent
	{
		 get { } //Length: 84
	}

	public string UserHostAddress
	{
		 get { } //Length: 32
	}

	public string UserHostName
	{
		 get { } //Length: 84
	}

	public String[] UserLanguages
	{
		 get { } //Length: 8
	}

	private static HttpListenerRequest() { }

	internal HttpListenerRequest(HttpListenerContext context) { }

	internal HttpListenerRequest() { }

	internal void AddHeader(string header) { }

	public IAsyncResult BeginGetClientCertificate(AsyncCallback requestCallback, object state) { }

	private void CreateQueryString(string query) { }

	public X509Certificate2 EndGetClientCertificate(IAsyncResult asyncResult) { }

	internal bool FinishInitialization() { }

	internal bool FlushInput() { }

	public String[] get_AcceptTypes() { }

	public int get_ClientCertificateError() { }

	public Encoding get_ContentEncoding() { }

	public long get_ContentLength64() { }

	public string get_ContentType() { }

	public CookieCollection get_Cookies() { }

	public bool get_HasEntityBody() { }

	public NameValueCollection get_Headers() { }

	public string get_HttpMethod() { }

	public Stream get_InputStream() { }

	public bool get_IsAuthenticated() { }

	public bool get_IsLocal() { }

	public bool get_IsSecureConnection() { }

	public bool get_IsWebSocketRequest() { }

	public bool get_KeepAlive() { }

	public IPEndPoint get_LocalEndPoint() { }

	public Version get_ProtocolVersion() { }

	public NameValueCollection get_QueryString() { }

	public string get_RawUrl() { }

	public IPEndPoint get_RemoteEndPoint() { }

	public Guid get_RequestTraceIdentifier() { }

	public string get_ServiceName() { }

	public TransportContext get_TransportContext() { }

	public Uri get_Url() { }

	public Uri get_UrlReferrer() { }

	public string get_UserAgent() { }

	public string get_UserHostAddress() { }

	public string get_UserHostName() { }

	public String[] get_UserLanguages() { }

	public X509Certificate2 GetClientCertificate() { }

	public Task<X509Certificate2> GetClientCertificateAsync() { }

	private static bool IsPredefinedScheme(string scheme) { }

	private static bool MaybeUri(string s) { }

	internal void SetRequestLine(string req) { }

	internal static string Unquote(string str) { }

}

