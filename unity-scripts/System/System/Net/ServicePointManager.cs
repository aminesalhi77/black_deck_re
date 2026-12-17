using System.Collections.Concurrent;
using System.Net.Security;

namespace System.Net;

public class ServicePointManager
{
	internal class SPKey
	{
		private Uri uri;

		private Uri proxy;

		private bool use_connect;

		public Uri Uri => null;

		public bool UseConnect => false;

		public bool UsesProxy => false;

		public SPKey(Uri uri, Uri proxy, bool use_connect)
		{
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public override bool Equals(object obj)
		{
			return false;
		}
	}

	private static ConcurrentDictionary<SPKey, ServicePoint> servicePoints;

	private static ICertificatePolicy policy;

	private static int defaultConnectionLimit;

	private static int maxServicePointIdleTime;

	private static int maxServicePoints;

	private static int dnsRefreshTimeout;

	private static bool _checkCRL;

	private static SecurityProtocolType _securityProtocol;

	private static bool expectContinue;

	private static bool useNagle;

	private static ServerCertValidationCallback server_cert_cb;

	private static bool tcp_keepalive;

	private static int tcp_keepalive_time;

	private static int tcp_keepalive_interval;

	public const int DefaultNonPersistentConnectionLimit = 4;

	public const int DefaultPersistentConnectionLimit = 10;

	[Obsolete("Use ServerCertificateValidationCallback instead", false)]
	public static ICertificatePolicy CertificatePolicy
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[System.MonoTODO("CRL checks not implemented")]
	public static bool CheckCertificateRevocationList
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public static int DefaultConnectionLimit
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public static int DnsRefreshTimeout
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[System.MonoTODO]
	public static bool EnableDnsRoundRobin
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public static int MaxServicePointIdleTime
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public static int MaxServicePoints
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[System.MonoTODO]
	public static bool ReusePort
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public static SecurityProtocolType SecurityProtocol
	{
		get
		{
			return SecurityProtocolType.SystemDefault;
		}
		set
		{
		}
	}

	internal static ServerCertValidationCallback ServerCertValidationCallback => null;

	public static RemoteCertificateValidationCallback ServerCertificateValidationCallback
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[System.MonoTODO("Always returns EncryptionPolicy.RequireEncryption.")]
	public static EncryptionPolicy EncryptionPolicy => EncryptionPolicy.RequireEncryption;

	public static bool Expect100Continue
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public static bool UseNagleAlgorithm
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	internal static bool DisableStrongCrypto => false;

	internal static bool DisableSendAuxRecord => false;

	[Obsolete("This API is no longer supported.", true)]
	public static CipherSuitesCallback ClientCipherSuitesCallback { get; set; }

	[Obsolete("This API is no longer supported.", true)]
	public static CipherSuitesCallback ServerCipherSuitesCallback { get; set; }

	static ServicePointManager()
	{
	}

	private ServicePointManager()
	{
	}

	internal static ICertificatePolicy GetLegacyCertificatePolicy()
	{
		return null;
	}

	private static Exception GetMustImplement()
	{
		return null;
	}

	public static void SetTcpKeepAlive(bool enabled, int keepAliveTime, int keepAliveInterval)
	{
	}

	public static ServicePoint FindServicePoint(Uri address)
	{
		return null;
	}

	public static ServicePoint FindServicePoint(string uriString, IWebProxy proxy)
	{
		return null;
	}

	public static ServicePoint FindServicePoint(Uri address, IWebProxy proxy)
	{
		return null;
	}

	internal static void CloseConnectionGroup(string connectionGroupName)
	{
	}

	internal static void RemoveServicePoint(ServicePoint sp)
	{
	}
}
