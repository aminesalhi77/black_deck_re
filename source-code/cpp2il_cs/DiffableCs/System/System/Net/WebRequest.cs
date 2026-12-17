namespace System.Net;

public abstract class WebRequest : MarshalByRefObject, ISerializable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass78_0
	{
		public WindowsIdentity currentUser; //Field offset: 0x10
		public WebRequest <>4__this; //Field offset: 0x18

		public <>c__DisplayClass78_0() { }

		internal Task<Stream> <GetRequestStreamAsync>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass79_0
	{
		public WindowsIdentity currentUser; //Field offset: 0x10
		public WebRequest <>4__this; //Field offset: 0x18

		public <>c__DisplayClass79_0() { }

		internal Task<WebResponse> <GetResponseAsync>b__1() { }

	}

	public class DesignerWebRequestCreate : IWebRequestCreate
	{

		public DesignerWebRequestCreate() { }

		public override WebRequest Create(Uri uri) { }

	}

	public class WebProxyWrapper : WebProxyWrapperOpaque
	{

		internal WebProxy WebProxy
		{
			internal get { } //Length: 8
		}

		internal WebProxyWrapper(WebProxy webProxy) { }

		internal WebProxy get_WebProxy() { }

	}

	public class WebProxyWrapperOpaque : IAutoWebProxy, IWebProxy
	{
		protected readonly WebProxy webProxy; //Field offset: 0x10

		public override ICredentials Credentials
		{
			 get { } //Length: 28
			 set { } //Length: 28
		}

		internal WebProxyWrapperOpaque(WebProxy webProxy) { }

		public override ICredentials get_Credentials() { }

		public override ProxyChain GetProxies(Uri destination) { }

		public override Uri GetProxy(Uri destination) { }

		public override bool IsBypassed(Uri host) { }

		public override void set_Credentials(ICredentials value) { }

	}

	internal const int DefaultTimeout = 100000; //Field offset: 0x0
	private static ArrayList s_PrefixList; //Field offset: 0x0
	private static object s_InternalSyncObject; //Field offset: 0x8
	private static Queue s_DefaultTimerQueue; //Field offset: 0x10
	private static DesignerWebRequestCreate webRequestCreate; //Field offset: 0x18
	private static IWebProxy s_DefaultWebProxy; //Field offset: 0x20
	private static bool s_DefaultWebProxyInitialized; //Field offset: 0x28
	private AuthenticationLevel m_AuthenticationLevel; //Field offset: 0x18
	private TokenImpersonationLevel m_ImpersonationLevel; //Field offset: 0x1C
	private RequestCachePolicy m_CachePolicy; //Field offset: 0x20
	private RequestCacheProtocol m_CacheProtocol; //Field offset: 0x28
	private RequestCacheBinding m_CacheBinding; //Field offset: 0x30

	public AuthenticationLevel AuthenticationLevel
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override RequestCachePolicy CachePolicy
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	internal RequestCacheProtocol CacheProtocol
	{
		internal get { } //Length: 8
		internal set { } //Length: 8
	}

	public override string ConnectionGroupName
	{
		 get { } //Length: 40
		 set { } //Length: 40
	}

	public override long ContentLength
	{
		 get { } //Length: 40
		 set { } //Length: 40
	}

	public override string ContentType
	{
		 get { } //Length: 40
		 set { } //Length: 40
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", True)]
	public override IWebRequestCreate CreatorInstance
	{
		 get { } //Length: 88
	}

	public override ICredentials Credentials
	{
		 get { } //Length: 40
		 set { } //Length: 40
	}

	public static RequestCachePolicy DefaultCachePolicy
	{
		 get { } //Length: 132
		 set { } //Length: 220
	}

	internal static Queue DefaultTimerQueue
	{
		internal get { } //Length: 88
	}

	public static IWebProxy DefaultWebProxy
	{
		 get { } //Length: 76
		 set { } //Length: 84
	}

	public override WebHeaderCollection Headers
	{
		 get { } //Length: 40
		 set { } //Length: 40
	}

	public TokenImpersonationLevel ImpersonationLevel
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal static IWebProxy InternalDefaultWebProxy
	{
		internal get { } //Length: 464
		internal set { } //Length: 400
	}

	private static object InternalSyncObject
	{
		private get { } //Length: 204
	}

	public override string Method
	{
		 get { } //Length: 40
		 set { } //Length: 40
	}

	public override bool PreAuthenticate
	{
		 get { } //Length: 40
		 set { } //Length: 40
	}

	internal static ArrayList PrefixList
	{
		internal get { } //Length: 412
		internal set { } //Length: 108
	}

	public override IWebProxy Proxy
	{
		 get { } //Length: 40
		 set { } //Length: 40
	}

	public override Uri RequestUri
	{
		 get { } //Length: 40
	}

	public override int Timeout
	{
		 get { } //Length: 40
		 set { } //Length: 40
	}

	public override bool UseDefaultCredentials
	{
		 get { } //Length: 40
		 set { } //Length: 40
	}

	private static WebRequest() { }

	protected WebRequest(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	protected WebRequest() { }

	[CompilerGenerated]
	private Task<Stream> <GetRequestStreamAsync>b__78_0() { }

	[CompilerGenerated]
	private Task<WebResponse> <GetResponseAsync>b__79_0() { }

	public override void Abort() { }

	public override IAsyncResult BeginGetRequestStream(AsyncCallback callback, object state) { }

	public override IAsyncResult BeginGetResponse(AsyncCallback callback, object state) { }

	public static WebRequest Create(Uri requestUri) { }

	private static WebRequest Create(Uri requestUri, bool useUriBase) { }

	public static WebRequest Create(string requestUriString) { }

	public static WebRequest CreateDefault(Uri requestUri) { }

	public static HttpWebRequest CreateHttp(string requestUriString) { }

	public static HttpWebRequest CreateHttp(Uri requestUri) { }

	public override Stream EndGetRequestStream(IAsyncResult asyncResult) { }

	public override WebResponse EndGetResponse(IAsyncResult asyncResult) { }

	public AuthenticationLevel get_AuthenticationLevel() { }

	public override RequestCachePolicy get_CachePolicy() { }

	internal RequestCacheProtocol get_CacheProtocol() { }

	public override string get_ConnectionGroupName() { }

	public override long get_ContentLength() { }

	public override string get_ContentType() { }

	public override IWebRequestCreate get_CreatorInstance() { }

	public override ICredentials get_Credentials() { }

	public static RequestCachePolicy get_DefaultCachePolicy() { }

	internal static Queue get_DefaultTimerQueue() { }

	public static IWebProxy get_DefaultWebProxy() { }

	public override WebHeaderCollection get_Headers() { }

	public TokenImpersonationLevel get_ImpersonationLevel() { }

	internal static IWebProxy get_InternalDefaultWebProxy() { }

	private static object get_InternalSyncObject() { }

	public override string get_Method() { }

	public override bool get_PreAuthenticate() { }

	internal static ArrayList get_PrefixList() { }

	public override IWebProxy get_Proxy() { }

	public override Uri get_RequestUri() { }

	public override int get_Timeout() { }

	public override bool get_UseDefaultCredentials() { }

	protected override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	public override Stream GetRequestStream() { }

	public override Task<Stream> GetRequestStreamAsync() { }

	public override WebResponse GetResponse() { }

	public override Task<WebResponse> GetResponseAsync() { }

	public static IWebProxy GetSystemWebProxy() { }

	internal static IWebProxy InternalGetSystemWebProxy() { }

	private void InternalSetCachePolicy(RequestCachePolicy policy) { }

	private static ArrayList PopulatePrefixList() { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", True)]
	public static void RegisterPortableWebRequestCreator(IWebRequestCreate creator) { }

	public static bool RegisterPrefix(string prefix, IWebRequestCreate creator) { }

	private WindowsIdentity SafeCaptureIdenity() { }

	public void set_AuthenticationLevel(AuthenticationLevel value) { }

	public override void set_CachePolicy(RequestCachePolicy value) { }

	internal void set_CacheProtocol(RequestCacheProtocol value) { }

	public override void set_ConnectionGroupName(string value) { }

	public override void set_ContentLength(long value) { }

	public override void set_ContentType(string value) { }

	public override void set_Credentials(ICredentials value) { }

	public static void set_DefaultCachePolicy(RequestCachePolicy value) { }

	public static void set_DefaultWebProxy(IWebProxy value) { }

	public override void set_Headers(WebHeaderCollection value) { }

	public void set_ImpersonationLevel(TokenImpersonationLevel value) { }

	internal static void set_InternalDefaultWebProxy(IWebProxy value) { }

	public override void set_Method(string value) { }

	public override void set_PreAuthenticate(bool value) { }

	internal static void set_PrefixList(ArrayList value) { }

	public override void set_Proxy(IWebProxy value) { }

	public override void set_Timeout(int value) { }

	public override void set_UseDefaultCredentials(bool value) { }

	internal void SetupCacheProtocol(Uri uri) { }

	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

}

