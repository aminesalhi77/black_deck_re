namespace System.Net;

public sealed class HttpListener : IDisposable
{
	internal sealed class ExtendedProtectionSelector : MulticastDelegate
	{

		public ExtendedProtectionSelector(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(HttpListenerRequest request, AsyncCallback callback, object object) { }

		public override ExtendedProtectionPolicy EndInvoke(IAsyncResult result) { }

		public override ExtendedProtectionPolicy Invoke(HttpListenerRequest request) { }

	}

	private MonoTlsProvider tlsProvider; //Field offset: 0x10
	private MonoTlsSettings tlsSettings; //Field offset: 0x18
	private X509Certificate certificate; //Field offset: 0x20
	private AuthenticationSchemes auth_schemes; //Field offset: 0x28
	private HttpListenerPrefixCollection prefixes; //Field offset: 0x30
	private AuthenticationSchemeSelector auth_selector; //Field offset: 0x38
	private string realm; //Field offset: 0x40
	private bool ignore_write_exceptions; //Field offset: 0x48
	private bool unsafe_ntlm_auth; //Field offset: 0x49
	private bool listening; //Field offset: 0x4A
	private bool disposed; //Field offset: 0x4B
	private readonly object _internalLock; //Field offset: 0x50
	private Hashtable registry; //Field offset: 0x58
	private ArrayList ctx_queue; //Field offset: 0x60
	private ArrayList wait_queue; //Field offset: 0x68
	private Hashtable connections; //Field offset: 0x70
	private ServiceNameStore defaultServiceNames; //Field offset: 0x78
	private ExtendedProtectionPolicy extendedProtectionPolicy; //Field offset: 0x80
	private ExtendedProtectionSelector extendedProtectionSelectorDelegate; //Field offset: 0x88

	public AuthenticationSchemes AuthenticationSchemes
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	public AuthenticationSchemeSelector AuthenticationSchemeSelectorDelegate
	{
		 get { } //Length: 8
		 set { } //Length: 44
	}

	public ServiceNameCollection DefaultServiceNames
	{
		 get { } //Length: 28
	}

	[MonoTODO("not used anywhere in the implementation")]
	public ExtendedProtectionPolicy ExtendedProtectionPolicy
	{
		 get { } //Length: 8
		 set { } //Length: 376
	}

	public ExtendedProtectionSelector ExtendedProtectionSelectorDelegate
	{
		 get { } //Length: 8
		 set { } //Length: 208
	}

	public bool IgnoreWriteExceptions
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	public bool IsListening
	{
		 get { } //Length: 8
	}

	public static bool IsSupported
	{
		 get { } //Length: 8
	}

	public HttpListenerPrefixCollection Prefixes
	{
		 get { } //Length: 24
	}

	public string Realm
	{
		 get { } //Length: 8
		 set { } //Length: 44
	}

	[MonoTODO]
	public HttpListenerTimeoutManager TimeoutManager
	{
		 get { } //Length: 56
	}

	[MonoTODO("Support for NTLM needs some loving.")]
	public bool UnsafeConnectionNtlmAuthentication
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	internal HttpListener(X509Certificate certificate, MonoTlsProvider tlsProvider, MonoTlsSettings tlsSettings) { }

	public HttpListener() { }

	public void Abort() { }

	internal void AddConnection(HttpConnection cnc) { }

	public IAsyncResult BeginGetContext(AsyncCallback callback, object state) { }

	internal void CheckDisposed() { }

	private void Cleanup(bool close_existing) { }

	private void Close(bool force) { }

	public void Close() { }

	internal SslStream CreateSslStream(Stream innerStream, bool ownsStream, RemoteCertificateValidationCallback callback) { }

	public HttpListenerContext EndGetContext(IAsyncResult asyncResult) { }

	public AuthenticationSchemes get_AuthenticationSchemes() { }

	public AuthenticationSchemeSelector get_AuthenticationSchemeSelectorDelegate() { }

	public ServiceNameCollection get_DefaultServiceNames() { }

	public ExtendedProtectionPolicy get_ExtendedProtectionPolicy() { }

	public ExtendedProtectionSelector get_ExtendedProtectionSelectorDelegate() { }

	public bool get_IgnoreWriteExceptions() { }

	public bool get_IsListening() { }

	public static bool get_IsSupported() { }

	public HttpListenerPrefixCollection get_Prefixes() { }

	public string get_Realm() { }

	public HttpListenerTimeoutManager get_TimeoutManager() { }

	public bool get_UnsafeConnectionNtlmAuthentication() { }

	public HttpListenerContext GetContext() { }

	public Task<HttpListenerContext> GetContextAsync() { }

	private HttpListenerContext GetContextFromQueue() { }

	internal X509Certificate LoadCertificateAndKey(IPAddress addr, int port) { }

	internal void RegisterContext(HttpListenerContext context) { }

	internal void RemoveConnection(HttpConnection cnc) { }

	internal AuthenticationSchemes SelectAuthenticationScheme(HttpListenerContext context) { }

	public void set_AuthenticationSchemes(AuthenticationSchemes value) { }

	public void set_AuthenticationSchemeSelectorDelegate(AuthenticationSchemeSelector value) { }

	public void set_ExtendedProtectionPolicy(ExtendedProtectionPolicy value) { }

	public void set_ExtendedProtectionSelectorDelegate(ExtendedProtectionSelector value) { }

	public void set_IgnoreWriteExceptions(bool value) { }

	public void set_Realm(string value) { }

	public void set_UnsafeConnectionNtlmAuthentication(bool value) { }

	public void Start() { }

	public void Stop() { }

	private override void System.IDisposable.Dispose() { }

	internal void UnregisterContext(HttpListenerContext context) { }

}

