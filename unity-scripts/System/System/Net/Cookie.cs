using System.Collections;
using System.Runtime.Serialization;

namespace System.Net;

[Serializable]
public sealed class Cookie
{
	internal const int MaxSupportedVersion = 1;

	internal const string CommentAttributeName = "Comment";

	internal const string CommentUrlAttributeName = "CommentURL";

	internal const string DiscardAttributeName = "Discard";

	internal const string DomainAttributeName = "Domain";

	internal const string ExpiresAttributeName = "Expires";

	internal const string MaxAgeAttributeName = "Max-Age";

	internal const string PathAttributeName = "Path";

	internal const string PortAttributeName = "Port";

	internal const string SecureAttributeName = "Secure";

	internal const string VersionAttributeName = "Version";

	internal const string HttpOnlyAttributeName = "HttpOnly";

	internal const string SeparatorLiteral = "; ";

	internal const string EqualsLiteral = "=";

	internal const string QuotesLiteral = "\"";

	internal const string SpecialAttributeLiteral = "$";

	internal static readonly char[] PortSplitDelimiters;

	internal static readonly char[] Reserved2Name;

	internal static readonly char[] Reserved2Value;

	private static Comparer staticComparer;

	private string m_comment;

	private Uri m_commentUri;

	private CookieVariant m_cookieVariant;

	private bool m_discard;

	private string m_domain;

	private bool m_domain_implicit;

	private DateTime m_expires;

	private string m_name;

	private string m_path;

	private bool m_path_implicit;

	private string m_port;

	private bool m_port_implicit;

	private int[] m_port_list;

	private bool m_secure;

	[OptionalField]
	private bool m_httpOnly;

	private DateTime m_timeStamp;

	private string m_value;

	private int m_version;

	private string m_domainKey;

	internal bool IsQuotedVersion;

	internal bool IsQuotedDomain;

	public string Comment
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Uri CommentUri
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool HttpOnly
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool Discard
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public string Domain
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private string _Domain => null;

	internal bool DomainImplicit
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool Expired
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public DateTime Expires
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public string Name
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string Path
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private string _Path => null;

	internal bool Plain => false;

	public string Port
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal int[] PortList => null;

	private string _Port => null;

	public bool Secure
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public DateTime TimeStamp => default;

	public string Value
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal CookieVariant Variant
	{
		get
		{
			return CookieVariant.Unknown;
		}
		set
		{
		}
	}

	internal string DomainKey => null;

	public int Version
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private string _Version => null;

	public Cookie()
	{
	}

	public Cookie(string name, string value)
	{
	}

	public Cookie(string name, string value, string path)
	{
	}

	public Cookie(string name, string value, string path, string domain)
	{
	}

	internal bool InternalSetName(string value)
	{
		return false;
	}

	internal Cookie Clone()
	{
		return null;
	}

	private static bool IsDomainEqualToHost(string domain, string host)
	{
		return false;
	}

	internal bool VerifySetDefaults(CookieVariant variant, Uri uri, bool isLocalDomain, string localDomain, bool set_default, bool isThrow)
	{
		return false;
	}

	private static bool DomainCharsTest(string name)
	{
		return false;
	}

	internal static IComparer GetComparer()
	{
		return null;
	}

	public override bool Equals(object comparand)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}

	internal string ToServerString()
	{
		return null;
	}
}
