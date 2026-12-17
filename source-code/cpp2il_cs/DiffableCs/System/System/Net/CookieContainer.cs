namespace System.Net;

public class CookieContainer
{
	public const int DefaultCookieLimit = 300; //Field offset: 0x0
	public const int DefaultPerDomainCookieLimit = 20; //Field offset: 0x0
	public const int DefaultCookieLengthLimit = 4096; //Field offset: 0x0
	private static readonly HeaderVariantInfo[] HeaderInfo; //Field offset: 0x0
	private Hashtable m_domainTable; //Field offset: 0x10
	private int m_maxCookieSize; //Field offset: 0x18
	private int m_maxCookies; //Field offset: 0x1C
	private int m_maxCookiesPerDomain; //Field offset: 0x20
	private int m_count; //Field offset: 0x24
	private string m_fqdnMyDomain; //Field offset: 0x28

	public int Capacity
	{
		 get { } //Length: 8
		 set { } //Length: 416
	}

	public int Count
	{
		 get { } //Length: 8
	}

	public int MaxCookieSize
	{
		 get { } //Length: 8
		 set { } //Length: 96
	}

	public int PerDomainCapacity
	{
		 get { } //Length: 8
		 set { } //Length: 164
	}

	private static CookieContainer() { }

	public CookieContainer(int capacity, int perDomainCapacity, int maxCookieSize) { }

	public CookieContainer() { }

	public CookieContainer(int capacity) { }

	public void Add(CookieCollection cookies) { }

	public void Add(Uri uri, CookieCollection cookies) { }

	public void Add(Uri uri, Cookie cookie) { }

	internal void Add(Cookie cookie, bool throwOnError) { }

	public void Add(Cookie cookie) { }

	private void AddRemoveDomain(string key, PathList value) { }

	private bool AgeCookies(string domain) { }

	private void BuildCookieCollectionFromDomainMatches(Uri uri, bool isSecure, int port, CookieCollection cookies, List<String> domainAttribute, bool matchOnlyPlainCookie) { }

	internal CookieCollection CookieCutter(Uri uri, string headerName, string setCookieHeader, bool isThrow) { }

	private int ExpireCollection(CookieCollection cc) { }

	public int get_Capacity() { }

	public int get_Count() { }

	public int get_MaxCookieSize() { }

	public int get_PerDomainCapacity() { }

	public string GetCookieHeader(Uri uri) { }

	internal string GetCookieHeader(Uri uri, out string optCookie2) { }

	public CookieCollection GetCookies(Uri uri) { }

	internal CookieCollection InternalGetCookies(Uri uri) { }

	internal bool IsLocalDomain(string host) { }

	private void MergeUpdateCollections(CookieCollection destination, CookieCollection source, int port, bool isSecure, bool isPlainOnly) { }

	public void set_Capacity(int value) { }

	public void set_MaxCookieSize(int value) { }

	public void set_PerDomainCapacity(int value) { }

	public void SetCookies(Uri uri, string cookieHeader) { }

}

