namespace System.Net;

public class ServicePointManager
{
	public class SPKey
	{
		private Uri uri; //Field offset: 0x10
		private Uri proxy; //Field offset: 0x18
		private bool use_connect; //Field offset: 0x20

		public Uri Uri
		{
			 get { } //Length: 8
		}

		public bool UseConnect
		{
			 get { } //Length: 8
		}

		public bool UsesProxy
		{
			 get { } //Length: 96
		}

		public SPKey(Uri uri, Uri proxy, bool use_connect) { }

		public virtual bool Equals(object obj) { }

		public Uri get_Uri() { }

		public bool get_UseConnect() { }

		public bool get_UsesProxy() { }

		public virtual int GetHashCode() { }

	}

	private static ConcurrentDictionary<SPKey, ServicePoint> servicePoints; //Field offset: 0x0
	public const int DefaultPersistentConnectionLimit = 10; //Field offset: 0x0
	public const int DefaultNonPersistentConnectionLimit = 4; //Field offset: 0x0
	private static ICertificatePolicy policy; //Field offset: 0x8
	private static int defaultConnectionLimit; //Field offset: 0x10
	private static int maxServicePointIdleTime; //Field offset: 0x14
	private static int maxServicePoints; //Field offset: 0x18
	private static int dnsRefreshTimeout; //Field offset: 0x1C
	private static bool _checkCRL; //Field offset: 0x20
	private static SecurityProtocolType _securityProtocol; //Field offset: 0x24
	private static bool expectContinue; //Field offset: 0x28
	private static bool useNagle; //Field offset: 0x29
	private static ServerCertValidationCallback server_cert_cb; //Field offset: 0x30
	private static bool tcp_keepalive; //Field offset: 0x38
	private static int tcp_keepalive_time; //Field offset: 0x3C
	private static int tcp_keepalive_interval; //Field offset: 0x40
	[CompilerGenerated]
	private static CipherSuitesCallback <ClientCipherSuitesCallback>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private static CipherSuitesCallback <ServerCipherSuitesCallback>k__BackingField; //Field offset: 0x50

	[Obsolete("Use ServerCertificateValidationCallback instead", False)]
	public static ICertificatePolicy CertificatePolicy
	{
		 get { } //Length: 196
		 set { } //Length: 96
	}

	[MonoTODO("CRL checks not implemented")]
	public static bool CheckCertificateRevocationList
	{
		 get { } //Length: 88
		 set { } //Length: 88
	}

	[Obsolete("This API is no longer supported.", True)]
	public static CipherSuitesCallback ClientCipherSuitesCallback
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		 set { } //Length: 96
	}

	public static int DefaultConnectionLimit
	{
		 get { } //Length: 88
		 set { } //Length: 172
	}

	internal static bool DisableSendAuxRecord
	{
		internal get { } //Length: 8
	}

	internal static bool DisableStrongCrypto
	{
		internal get { } //Length: 8
	}

	public static int DnsRefreshTimeout
	{
		 get { } //Length: 88
		 set { } //Length: 152
	}

	[MonoTODO]
	public static bool EnableDnsRoundRobin
	{
		 get { } //Length: 52
		 set { } //Length: 52
	}

	[MonoTODO("Always returns EncryptionPolicy.RequireEncryption.")]
	public static EncryptionPolicy EncryptionPolicy
	{
		 get { } //Length: 8
	}

	public static bool Expect100Continue
	{
		 get { } //Length: 88
		 set { } //Length: 96
	}

	public static int MaxServicePointIdleTime
	{
		 get { } //Length: 88
		 set { } //Length: 172
	}

	public static int MaxServicePoints
	{
		 get { } //Length: 88
		 set { } //Length: 168
	}

	[MonoTODO]
	public static bool ReusePort
	{
		 get { } //Length: 8
		 set { } //Length: 56
	}

	public static SecurityProtocolType SecurityProtocol
	{
		 get { } //Length: 88
		 set { } //Length: 92
	}

	public static RemoteCertificateValidationCallback ServerCertificateValidationCallback
	{
		 get { } //Length: 136
		 set { } //Length: 180
	}

	internal static ServerCertValidationCallback ServerCertValidationCallback
	{
		internal get { } //Length: 88
	}

	[Obsolete("This API is no longer supported.", True)]
	public static CipherSuitesCallback ServerCipherSuitesCallback
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		 set { } //Length: 96
	}

	public static bool UseNagleAlgorithm
	{
		 get { } //Length: 88
		 set { } //Length: 96
	}

	private static ServicePointManager() { }

	private ServicePointManager() { }

	internal static void CloseConnectionGroup(string connectionGroupName) { }

	public static ServicePoint FindServicePoint(string uriString, IWebProxy proxy) { }

	public static ServicePoint FindServicePoint(Uri address, IWebProxy proxy) { }

	public static ServicePoint FindServicePoint(Uri address) { }

	public static ICertificatePolicy get_CertificatePolicy() { }

	public static bool get_CheckCertificateRevocationList() { }

	[CompilerGenerated]
	public static CipherSuitesCallback get_ClientCipherSuitesCallback() { }

	public static int get_DefaultConnectionLimit() { }

	internal static bool get_DisableSendAuxRecord() { }

	internal static bool get_DisableStrongCrypto() { }

	public static int get_DnsRefreshTimeout() { }

	public static bool get_EnableDnsRoundRobin() { }

	public static EncryptionPolicy get_EncryptionPolicy() { }

	public static bool get_Expect100Continue() { }

	public static int get_MaxServicePointIdleTime() { }

	public static int get_MaxServicePoints() { }

	public static bool get_ReusePort() { }

	public static SecurityProtocolType get_SecurityProtocol() { }

	public static RemoteCertificateValidationCallback get_ServerCertificateValidationCallback() { }

	internal static ServerCertValidationCallback get_ServerCertValidationCallback() { }

	[CompilerGenerated]
	public static CipherSuitesCallback get_ServerCipherSuitesCallback() { }

	public static bool get_UseNagleAlgorithm() { }

	internal static ICertificatePolicy GetLegacyCertificatePolicy() { }

	private static Exception GetMustImplement() { }

	internal static void RemoveServicePoint(ServicePoint sp) { }

	public static void set_CertificatePolicy(ICertificatePolicy value) { }

	public static void set_CheckCertificateRevocationList(bool value) { }

	[CompilerGenerated]
	public static void set_ClientCipherSuitesCallback(CipherSuitesCallback value) { }

	public static void set_DefaultConnectionLimit(int value) { }

	public static void set_DnsRefreshTimeout(int value) { }

	public static void set_EnableDnsRoundRobin(bool value) { }

	public static void set_Expect100Continue(bool value) { }

	public static void set_MaxServicePointIdleTime(int value) { }

	public static void set_MaxServicePoints(int value) { }

	public static void set_ReusePort(bool value) { }

	public static void set_SecurityProtocol(SecurityProtocolType value) { }

	public static void set_ServerCertificateValidationCallback(RemoteCertificateValidationCallback value) { }

	[CompilerGenerated]
	public static void set_ServerCipherSuitesCallback(CipherSuitesCallback value) { }

	public static void set_UseNagleAlgorithm(bool value) { }

	public static void SetTcpKeepAlive(bool enabled, int keepAliveTime, int keepAliveInterval) { }

}

