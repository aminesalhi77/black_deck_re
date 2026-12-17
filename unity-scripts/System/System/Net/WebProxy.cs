using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;

namespace System.Net;

[Serializable]
public class WebProxy : IAutoWebProxy, IWebProxy, ISerializable
{
	private bool _UseRegistry;

	private bool _BypassOnLocal;

	private bool m_EnableAutoproxy;

	private Uri _ProxyAddress;

	private ArrayList _BypassList;

	private ICredentials _Credentials;

	private Regex[] _RegExBypassList;

	private Hashtable _ProxyHostAddresses;

	private AutoWebProxyScriptEngine m_ScriptEngine;

	public Uri Address
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal bool AutoDetect
	{
		set
		{
		}
	}

	internal Uri ScriptLocation
	{
		set
		{
		}
	}

	public bool BypassProxyOnLocal
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public string[] BypassList
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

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

	public bool UseDefaultCredentials
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public ArrayList BypassArrayList => null;

	internal AutoWebProxyScriptEngine ScriptEngine
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public WebProxy()
	{
	}

	public WebProxy(Uri Address)
	{
	}

	public WebProxy(Uri Address, bool BypassOnLocal)
	{
	}

	public WebProxy(Uri Address, bool BypassOnLocal, string[] BypassList)
	{
	}

	public WebProxy(Uri Address, bool BypassOnLocal, string[] BypassList, ICredentials Credentials)
	{
	}

	public WebProxy(string Host, int Port)
	{
	}

	public WebProxy(string Address)
	{
	}

	public WebProxy(string Address, bool BypassOnLocal)
	{
	}

	public WebProxy(string Address, bool BypassOnLocal, string[] BypassList)
	{
	}

	public WebProxy(string Address, bool BypassOnLocal, string[] BypassList, ICredentials Credentials)
	{
	}

	internal void CheckForChanges()
	{
	}

	public Uri GetProxy(Uri destination)
	{
		return null;
	}

	private static Uri CreateProxyUri(string address)
	{
		return null;
	}

	private void UpdateRegExList(bool canThrow)
	{
	}

	private bool IsMatchInBypassList(Uri input)
	{
		return false;
	}

	private bool IsLocal(Uri host)
	{
		return false;
	}

	private bool IsLocalInProxyHash(Uri host)
	{
		return false;
	}

	public bool IsBypassed(Uri host)
	{
		return false;
	}

	private bool IsBypassedManual(Uri host)
	{
		return false;
	}

	[Obsolete("This method has been deprecated. Please use the proxy selected for you by default. http://go.microsoft.com/fwlink/?linkid=14202")]
	public static WebProxy GetDefaultProxy()
	{
		return null;
	}

	protected WebProxy(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	protected virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	public static IWebProxy CreateDefaultProxy()
	{
		return null;
	}

	internal WebProxy(bool enableAutoproxy)
	{
	}

	internal void DeleteScriptEngine()
	{
	}

	internal void UnsafeUpdateFromRegistry()
	{
	}

	internal void Update(WebProxyData webProxyData)
	{
	}

	ProxyChain IAutoWebProxy.GetProxies(Uri destination)
	{
		return null;
	}

	private bool GetProxyAuto(Uri destination, out Uri proxyUri)
	{
		proxyUri = null;
		return false;
	}

	private bool IsBypassedAuto(Uri destination, out bool isBypassed)
	{
		isBypassed = default;
		return false;
	}

	internal Uri[] GetProxiesAuto(Uri destination, ref int syncStatus)
	{
		return null;
	}

	internal void AbortGetProxiesAuto(ref int syncStatus)
	{
	}

	internal Uri GetProxyAutoFailover(Uri destination)
	{
		return null;
	}

	private static bool AreAllBypassed(IEnumerable<string> proxies, bool checkFirstOnly)
	{
		return false;
	}

	private static Uri ProxyUri(string proxyName)
	{
		return null;
	}
}
