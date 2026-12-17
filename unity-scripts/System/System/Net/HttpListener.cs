using System.Collections;
using System.IO;
using System.Net.Security;
using System.Security.Authentication.ExtendedProtection;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using Mono.Security.Interface;

namespace System.Net;

public sealed class HttpListener : IDisposable
{
	public delegate ExtendedProtectionPolicy ExtendedProtectionSelector(HttpListenerRequest request);

	private MonoTlsProvider tlsProvider;

	private MonoTlsSettings tlsSettings;

	private X509Certificate certificate;

	private AuthenticationSchemes auth_schemes;

	private HttpListenerPrefixCollection prefixes;

	private AuthenticationSchemeSelector auth_selector;

	private string realm;

	private bool ignore_write_exceptions;

	private bool unsafe_ntlm_auth;

	private bool listening;

	private bool disposed;

	private readonly object _internalLock;

	private Hashtable registry;

	private ArrayList ctx_queue;

	private ArrayList wait_queue;

	private Hashtable connections;

	private ServiceNameStore defaultServiceNames;

	private ExtendedProtectionPolicy extendedProtectionPolicy;

	private ExtendedProtectionSelector extendedProtectionSelectorDelegate;

	public AuthenticationSchemes AuthenticationSchemes
	{
		get
		{
			return AuthenticationSchemes.None;
		}
		set
		{
		}
	}

	public AuthenticationSchemeSelector AuthenticationSchemeSelectorDelegate
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public ExtendedProtectionSelector ExtendedProtectionSelectorDelegate
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool IgnoreWriteExceptions
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsListening => false;

	public static bool IsSupported => false;

	public HttpListenerPrefixCollection Prefixes => null;

	[System.MonoTODO]
	public HttpListenerTimeoutManager TimeoutManager => null;

	[System.MonoTODO("not used anywhere in the implementation")]
	public ExtendedProtectionPolicy ExtendedProtectionPolicy
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public ServiceNameCollection DefaultServiceNames => null;

	public string Realm
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[System.MonoTODO("Support for NTLM needs some loving.")]
	public bool UnsafeConnectionNtlmAuthentication
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	internal HttpListener(X509Certificate certificate, MonoTlsProvider tlsProvider, MonoTlsSettings tlsSettings)
	{
	}

	internal X509Certificate LoadCertificateAndKey(IPAddress addr, int port)
	{
		return null;
	}

	internal SslStream CreateSslStream(Stream innerStream, bool ownsStream, RemoteCertificateValidationCallback callback)
	{
		return null;
	}

	public HttpListener()
	{
	}

	public void Abort()
	{
	}

	public void Close()
	{
	}

	private void Close(bool force)
	{
	}

	private void Cleanup(bool close_existing)
	{
	}

	public IAsyncResult BeginGetContext(AsyncCallback callback, object state)
	{
		return null;
	}

	public HttpListenerContext EndGetContext(IAsyncResult asyncResult)
	{
		return null;
	}

	internal AuthenticationSchemes SelectAuthenticationScheme(HttpListenerContext context)
	{
		return AuthenticationSchemes.None;
	}

	public HttpListenerContext GetContext()
	{
		return null;
	}

	public void Start()
	{
	}

	public void Stop()
	{
	}

	void IDisposable.Dispose()
	{
	}

	public Task<HttpListenerContext> GetContextAsync()
	{
		return null;
	}

	internal void CheckDisposed()
	{
	}

	private HttpListenerContext GetContextFromQueue()
	{
		return null;
	}

	internal void RegisterContext(HttpListenerContext context)
	{
	}

	internal void UnregisterContext(HttpListenerContext context)
	{
	}

	internal void AddConnection(HttpConnection cnc)
	{
	}

	internal void RemoveConnection(HttpConnection cnc)
	{
	}
}
