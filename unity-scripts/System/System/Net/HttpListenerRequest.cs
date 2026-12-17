using System.Collections.Specialized;
using System.IO;
using System.Security.Authentication.ExtendedProtection;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace System.Net;

public sealed class HttpListenerRequest
{
	private class Context : TransportContext
	{
		public override ChannelBinding GetChannelBinding(ChannelBindingKind kind)
		{
			return null;
		}
	}

	private delegate X509Certificate2 GCCDelegate();

	private string[] accept_types;

	private Encoding content_encoding;

	private long content_length;

	private bool cl_set;

	private CookieCollection cookies;

	private WebHeaderCollection headers;

	private string method;

	private Stream input_stream;

	private Version version;

	private NameValueCollection query_string;

	private string raw_url;

	private Uri url;

	private Uri referrer;

	private string[] user_languages;

	private HttpListenerContext context;

	private bool is_chunked;

	private bool ka_set;

	private bool keep_alive;

	private GCCDelegate gcc_delegate;

	private static byte[] _100continue;

	private static char[] separators;

	public string[] AcceptTypes => null;

	public int ClientCertificateError => 0;

	public Encoding ContentEncoding => null;

	public long ContentLength64 => 0L;

	public string ContentType => null;

	public CookieCollection Cookies => null;

	public bool HasEntityBody => false;

	public NameValueCollection Headers => null;

	public string HttpMethod => null;

	public Stream InputStream => null;

	[System.MonoTODO("Always returns false")]
	public bool IsAuthenticated => false;

	public bool IsLocal => false;

	public bool IsSecureConnection => false;

	public bool KeepAlive => false;

	public IPEndPoint LocalEndPoint => null;

	public Version ProtocolVersion => null;

	public NameValueCollection QueryString => null;

	public string RawUrl => null;

	public IPEndPoint RemoteEndPoint => null;

	[System.MonoTODO("Always returns Guid.Empty")]
	public Guid RequestTraceIdentifier => default;

	public Uri Url => null;

	public Uri UrlReferrer => null;

	public string UserAgent => null;

	public string UserHostAddress => null;

	public string UserHostName => null;

	public string[] UserLanguages => null;

	[System.MonoTODO]
	public string ServiceName => null;

	public TransportContext TransportContext => null;

	[System.MonoTODO]
	public bool IsWebSocketRequest => false;

	internal HttpListenerRequest(HttpListenerContext context)
	{
	}

	internal void SetRequestLine(string req)
	{
	}

	private void CreateQueryString(string query)
	{
	}

	private static bool MaybeUri(string s)
	{
		return false;
	}

	private static bool IsPredefinedScheme(string scheme)
	{
		return false;
	}

	internal bool FinishInitialization()
	{
		return false;
	}

	internal static string Unquote(string str)
	{
		return null;
	}

	internal void AddHeader(string header)
	{
	}

	internal bool FlushInput()
	{
		return false;
	}

	public IAsyncResult BeginGetClientCertificate(AsyncCallback requestCallback, object state)
	{
		return null;
	}

	public X509Certificate2 EndGetClientCertificate(IAsyncResult asyncResult)
	{
		return null;
	}

	public X509Certificate2 GetClientCertificate()
	{
		return null;
	}

	public Task<X509Certificate2> GetClientCertificateAsync()
	{
		return null;
	}

	internal HttpListenerRequest()
	{
	}
}
