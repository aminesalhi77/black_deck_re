namespace System.Net;

public class ServicePoint
{
	private readonly Uri uri; //Field offset: 0x10
	private DateTime lastDnsResolve; //Field offset: 0x18
	private Version protocolVersion; //Field offset: 0x20
	private IPHostEntry host; //Field offset: 0x28
	private bool usesProxy; //Field offset: 0x30
	private bool sendContinue; //Field offset: 0x31
	private bool useConnect; //Field offset: 0x32
	private object hostE; //Field offset: 0x38
	private bool useNagle; //Field offset: 0x40
	private BindIPEndPoint endPointCallback; //Field offset: 0x48
	private bool tcp_keepalive; //Field offset: 0x50
	private int tcp_keepalive_time; //Field offset: 0x54
	private int tcp_keepalive_interval; //Field offset: 0x58
	private bool disposed; //Field offset: 0x5C
	private int connectionLeaseTimeout; //Field offset: 0x60
	private int receiveBufferSize; //Field offset: 0x64
	[CompilerGenerated]
	private readonly SPKey <Key>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private ServicePointScheduler <Scheduler>k__BackingField; //Field offset: 0x70
	private int connectionLimit; //Field offset: 0x78
	private int maxIdleTime; //Field offset: 0x7C
	private object m_ServerCertificateOrBytes; //Field offset: 0x80
	private object m_ClientCertificateOrBytes; //Field offset: 0x88

	public Uri Address
	{
		 get { } //Length: 8
	}

	public BindIPEndPoint BindIPEndPointDelegate
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public X509Certificate Certificate
	{
		 get { } //Length: 400
	}

	public X509Certificate ClientCertificate
	{
		 get { } //Length: 400
	}

	public int ConnectionLeaseTimeout
	{
		 get { } //Length: 8
		 set { } //Length: 96
	}

	public int ConnectionLimit
	{
		 get { } //Length: 8
		 set { } //Length: 44
	}

	public string ConnectionName
	{
		 get { } //Length: 28
	}

	public int CurrentConnections
	{
		 get { } //Length: 44
	}

	public bool Expect100Continue
	{
		 get { } //Length: 4
		 set { } //Length: 12
	}

	private bool HasTimedOut
	{
		private get { } //Length: 300
	}

	internal IPHostEntry HostEntry
	{
		internal get { } //Length: 1000
	}

	public DateTime IdleSince
	{
		 get { } //Length: 152
	}

	internal SPKey Key
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	public int MaxIdleTime
	{
		 get { } //Length: 8
		 set { } //Length: 44
	}

	public override Version ProtocolVersion
	{
		 get { } //Length: 8
	}

	public int ReceiveBufferSize
	{
		 get { } //Length: 8
		 set { } //Length: 96
	}

	private ServicePointScheduler Scheduler
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal bool SendContinue
	{
		internal get { } //Length: 156
		internal set { } //Length: 12
	}

	public bool SupportsPipelining
	{
		 get { } //Length: 108
	}

	internal bool UseConnect
	{
		internal get { } //Length: 8
		internal set { } //Length: 12
	}

	public bool UseNagleAlgorithm
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	internal bool UsesProxy
	{
		internal get { } //Length: 8
		internal set { } //Length: 12
	}

	internal ServicePoint(SPKey key, Uri uri, int connectionLimit, int maxIdleTime) { }

	internal ServicePoint() { }

	internal bool CallEndPointDelegate(Socket sock, IPEndPoint remote) { }

	public bool CloseConnectionGroup(string connectionGroupName) { }

	internal void FreeServicePoint() { }

	public Uri get_Address() { }

	public BindIPEndPoint get_BindIPEndPointDelegate() { }

	public X509Certificate get_Certificate() { }

	public X509Certificate get_ClientCertificate() { }

	public int get_ConnectionLeaseTimeout() { }

	public int get_ConnectionLimit() { }

	public string get_ConnectionName() { }

	public int get_CurrentConnections() { }

	public bool get_Expect100Continue() { }

	private bool get_HasTimedOut() { }

	internal IPHostEntry get_HostEntry() { }

	public DateTime get_IdleSince() { }

	[CompilerGenerated]
	internal SPKey get_Key() { }

	public int get_MaxIdleTime() { }

	public override Version get_ProtocolVersion() { }

	public int get_ReceiveBufferSize() { }

	[CompilerGenerated]
	private ServicePointScheduler get_Scheduler() { }

	internal bool get_SendContinue() { }

	public bool get_SupportsPipelining() { }

	internal bool get_UseConnect() { }

	public bool get_UseNagleAlgorithm() { }

	internal bool get_UsesProxy() { }

	internal void KeepAliveSetup(Socket socket) { }

	private static void PutBytes(Byte[] bytes, uint v, int offset) { }

	internal void SendRequest(WebOperation operation, string groupName) { }

	public void set_BindIPEndPointDelegate(BindIPEndPoint value) { }

	public void set_ConnectionLeaseTimeout(int value) { }

	public void set_ConnectionLimit(int value) { }

	public void set_Expect100Continue(bool value) { }

	public void set_MaxIdleTime(int value) { }

	public void set_ReceiveBufferSize(int value) { }

	[CompilerGenerated]
	private void set_Scheduler(ServicePointScheduler value) { }

	internal void set_SendContinue(bool value) { }

	internal void set_UseConnect(bool value) { }

	public void set_UseNagleAlgorithm(bool value) { }

	internal void set_UsesProxy(bool value) { }

	public void SetTcpKeepAlive(bool enabled, int keepAliveTime, int keepAliveInterval) { }

	internal void SetVersion(Version version) { }

	internal void UpdateClientCertificate(X509Certificate certificate) { }

	internal void UpdateServerCertificate(X509Certificate certificate) { }

}

