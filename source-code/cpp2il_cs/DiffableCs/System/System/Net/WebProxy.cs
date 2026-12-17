namespace System.Net;

public class WebProxy : IAutoWebProxy, IWebProxy, ISerializable
{
	private bool _UseRegistry; //Field offset: 0x10
	private bool _BypassOnLocal; //Field offset: 0x11
	private bool m_EnableAutoproxy; //Field offset: 0x12
	private Uri _ProxyAddress; //Field offset: 0x18
	private ArrayList _BypassList; //Field offset: 0x20
	private ICredentials _Credentials; //Field offset: 0x28
	private Regex[] _RegExBypassList; //Field offset: 0x30
	private Hashtable _ProxyHostAddresses; //Field offset: 0x38
	private AutoWebProxyScriptEngine m_ScriptEngine; //Field offset: 0x40

	public Uri Address
	{
		 get { } //Length: 8
		 set { } //Length: 80
	}

	internal bool AutoDetect
	{
		internal set { } //Length: 132
	}

	public ArrayList BypassArrayList
	{
		 get { } //Length: 112
	}

	public String[] BypassList
	{
		 get { } //Length: 280
		 set { } //Length: 144
	}

	public bool BypassProxyOnLocal
	{
		 get { } //Length: 8
		 set { } //Length: 60
	}

	public override ICredentials Credentials
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal AutoWebProxyScriptEngine ScriptEngine
	{
		internal get { } //Length: 8
		internal set { } //Length: 8
	}

	internal Uri ScriptLocation
	{
		internal set { } //Length: 132
	}

	public bool UseDefaultCredentials
	{
		 get { } //Length: 124
		 set { } //Length: 120
	}

	public WebProxy() { }

	public WebProxy(Uri Address) { }

	public WebProxy(Uri Address, bool BypassOnLocal) { }

	public WebProxy(Uri Address, bool BypassOnLocal, String[] BypassList) { }

	public WebProxy(Uri Address, bool BypassOnLocal, String[] BypassList, ICredentials Credentials) { }

	public WebProxy(string Host, int Port) { }

	public WebProxy(string Address) { }

	public WebProxy(string Address, bool BypassOnLocal) { }

	public WebProxy(string Address, bool BypassOnLocal, String[] BypassList) { }

	public WebProxy(string Address, bool BypassOnLocal, String[] BypassList, ICredentials Credentials) { }

	internal WebProxy(bool enableAutoproxy) { }

	protected WebProxy(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	internal void AbortGetProxiesAuto(ref int syncStatus) { }

	private static bool AreAllBypassed(IEnumerable<String> proxies, bool checkFirstOnly) { }

	internal void CheckForChanges() { }

	public static IWebProxy CreateDefaultProxy() { }

	private static Uri CreateProxyUri(string address) { }

	internal void DeleteScriptEngine() { }

	public Uri get_Address() { }

	public ArrayList get_BypassArrayList() { }

	public String[] get_BypassList() { }

	public bool get_BypassProxyOnLocal() { }

	public override ICredentials get_Credentials() { }

	internal AutoWebProxyScriptEngine get_ScriptEngine() { }

	public bool get_UseDefaultCredentials() { }

	[Obsolete("This method has been deprecated. Please use the proxy selected for you by default. http://go.microsoft.com/fwlink/?linkid=14202")]
	public static WebProxy GetDefaultProxy() { }

	protected override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	internal Uri[] GetProxiesAuto(Uri destination, ref int syncStatus) { }

	public override Uri GetProxy(Uri destination) { }

	private bool GetProxyAuto(Uri destination, out Uri proxyUri) { }

	internal Uri GetProxyAutoFailover(Uri destination) { }

	public override bool IsBypassed(Uri host) { }

	private bool IsBypassedAuto(Uri destination, out bool isBypassed) { }

	private bool IsBypassedManual(Uri host) { }

	private bool IsLocal(Uri host) { }

	private bool IsLocalInProxyHash(Uri host) { }

	private bool IsMatchInBypassList(Uri input) { }

	private static Uri ProxyUri(string proxyName) { }

	public void set_Address(Uri value) { }

	internal void set_AutoDetect(bool value) { }

	public void set_BypassList(String[] value) { }

	public void set_BypassProxyOnLocal(bool value) { }

	public override void set_Credentials(ICredentials value) { }

	internal void set_ScriptEngine(AutoWebProxyScriptEngine value) { }

	internal void set_ScriptLocation(Uri value) { }

	public void set_UseDefaultCredentials(bool value) { }

	private override ProxyChain System.Net.IAutoWebProxy.GetProxies(Uri destination) { }

	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	internal void UnsafeUpdateFromRegistry() { }

	internal void Update(WebProxyData webProxyData) { }

	private void UpdateRegExList(bool canThrow) { }

}

