using System.Collections;
using System.ComponentModel;
using System.IO;
using System.Net.Cache;
using System.Net.Security;
using System.Runtime.Serialization;
using System.Security.Principal;
using System.Threading.Tasks;

namespace System.Net;

[Serializable]
public abstract class WebRequest : MarshalByRefObject, ISerializable
{
	internal class DesignerWebRequestCreate : IWebRequestCreate
	{
		public WebRequest Create(Uri uri)
		{
			return null;
		}
	}

	internal class WebProxyWrapperOpaque : IAutoWebProxy, IWebProxy
	{
		protected readonly WebProxy webProxy;

		public ICredentials Credentials
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		internal WebProxyWrapperOpaque(WebProxy webProxy)
		{
		}

		public Uri GetProxy(Uri destination)
		{
			return null;
		}

		public bool IsBypassed(Uri host)
		{
			return false;
		}

		public ProxyChain GetProxies(Uri destination)
		{
			return null;
		}
	}

	internal class WebProxyWrapper : WebProxyWrapperOpaque
	{
		internal WebProxy WebProxy => null;

		internal WebProxyWrapper(WebProxy webProxy)
			: base(null)
		{
		}
	}

	internal const int DefaultTimeout = 100000;

	private static ArrayList s_PrefixList;

	private static object s_InternalSyncObject;

	private static TimerThread.Queue s_DefaultTimerQueue;

	private AuthenticationLevel m_AuthenticationLevel;

	private TokenImpersonationLevel m_ImpersonationLevel;

	private RequestCachePolicy m_CachePolicy;

	private RequestCacheProtocol m_CacheProtocol;

	private RequestCacheBinding m_CacheBinding;

	private static DesignerWebRequestCreate webRequestCreate;

	private static IWebProxy s_DefaultWebProxy;

	private static bool s_DefaultWebProxyInitialized;

	[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public virtual IWebRequestCreate CreatorInstance => null;

	private static object InternalSyncObject => null;

	internal static TimerThread.Queue DefaultTimerQueue => null;

	internal static ArrayList PrefixList
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public static RequestCachePolicy DefaultCachePolicy
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual RequestCachePolicy CachePolicy
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual string Method
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual Uri RequestUri => null;

	public virtual string ConnectionGroupName
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual WebHeaderCollection Headers
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual long ContentLength
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	public virtual string ContentType
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual ICredentials Credentials
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual bool UseDefaultCredentials
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public virtual IWebProxy Proxy
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual bool PreAuthenticate
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public virtual int Timeout
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	internal RequestCacheProtocol CacheProtocol
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public AuthenticationLevel AuthenticationLevel
	{
		get
		{
			return AuthenticationLevel.None;
		}
		set
		{
		}
	}

	public TokenImpersonationLevel ImpersonationLevel
	{
		get
		{
			return TokenImpersonationLevel.None;
		}
		set
		{
		}
	}

	internal static IWebProxy InternalDefaultWebProxy
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public static IWebProxy DefaultWebProxy
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", true)]
	public static void RegisterPortableWebRequestCreator(IWebRequestCreate creator)
	{
	}

	private static WebRequest Create(Uri requestUri, bool useUriBase)
	{
		return null;
	}

	public static WebRequest Create(string requestUriString)
	{
		return null;
	}

	public static WebRequest Create(Uri requestUri)
	{
		return null;
	}

	public static WebRequest CreateDefault(Uri requestUri)
	{
		return null;
	}

	public static HttpWebRequest CreateHttp(string requestUriString)
	{
		return null;
	}

	public static HttpWebRequest CreateHttp(Uri requestUri)
	{
		return null;
	}

	public static bool RegisterPrefix(string prefix, IWebRequestCreate creator)
	{
		return false;
	}

	private static ArrayList PopulatePrefixList()
	{
		return null;
	}

	protected WebRequest()
	{
	}

	protected WebRequest(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	protected virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	private void InternalSetCachePolicy(RequestCachePolicy policy)
	{
	}

	public virtual Stream GetRequestStream()
	{
		return null;
	}

	public virtual WebResponse GetResponse()
	{
		return null;
	}

	public virtual IAsyncResult BeginGetResponse(AsyncCallback callback, object state)
	{
		return null;
	}

	public virtual WebResponse EndGetResponse(IAsyncResult asyncResult)
	{
		return null;
	}

	public virtual IAsyncResult BeginGetRequestStream(AsyncCallback callback, object state)
	{
		return null;
	}

	public virtual Stream EndGetRequestStream(IAsyncResult asyncResult)
	{
		return null;
	}

	public virtual Task<Stream> GetRequestStreamAsync()
	{
		return null;
	}

	public virtual Task<WebResponse> GetResponseAsync()
	{
		return null;
	}

	private WindowsIdentity SafeCaptureIdenity()
	{
		return null;
	}

	public virtual void Abort()
	{
	}

	public static IWebProxy GetSystemWebProxy()
	{
		return null;
	}

	internal static IWebProxy InternalGetSystemWebProxy()
	{
		return null;
	}

	internal void SetupCacheProtocol(Uri uri)
	{
	}
}
