namespace System.Net;

[ComVisible(True)]
[DefaultMember("Item")]
public class WebHeaderCollection : NameValueCollection, ISerializable
{
	public static class HeaderEncoding
	{

		[FriendAccessAllowed]
		internal static string DecodeUtf8FromString(string input) { }

		internal static int GetByteCount(string myString) { }

		internal static void GetBytes(string myString, int charIndex, int charCount, Byte[] bytes, int byteIndex) { }

		internal static Byte[] GetBytes(string myString) { }

		internal static string GetString(Byte[] bytes, int byteIndex, int byteCount) { }

		internal static string GetString(Byte* pBytes, int byteCount) { }

	}

	private enum RfcChar
	{
		High = 0,
		Reg = 1,
		Ctl = 2,
		CR = 3,
		LF = 4,
		WS = 5,
		Colon = 6,
		Delim = 7,
	}

	private const int ApproxAveHeaderLineSize = 30; //Field offset: 0x0
	private const int c_XPoweredBy = 17; //Field offset: 0x0
	private const int c_XAspNetVersion = 16; //Field offset: 0x0
	private const int c_WwwAuthenticate = 15; //Field offset: 0x0
	private const int c_Via = 14; //Field offset: 0x0
	private const int c_Server = 13; //Field offset: 0x0
	private const int c_SetCookie = 12; //Field offset: 0x0
	private const int c_SetCookie2 = 11; //Field offset: 0x0
	private const int c_P3P = 10; //Field offset: 0x0
	private const int c_ProxyAuthenticate = 9; //Field offset: 0x0
	private const int c_Location = 8; //Field offset: 0x0
	private const int c_ETag = 6; //Field offset: 0x0
	private const int c_LastModified = 7; //Field offset: 0x0
	private const int c_Date = 4; //Field offset: 0x0
	private const int c_ContentType = 3; //Field offset: 0x0
	private const int c_CacheControl = 2; //Field offset: 0x0
	private const int c_ContentLength = 1; //Field offset: 0x0
	private const int c_AcceptRanges = 0; //Field offset: 0x0
	private static readonly HeaderInfoTable HInfo; //Field offset: 0x0
	private const int ApproxHighAvgNumHeaders = 16; //Field offset: 0x0
	private const int c_Expires = 5; //Field offset: 0x0
	private static readonly String[] s_CommonHeaderNames; //Field offset: 0x8
	private static readonly SByte[] s_CommonHeaderHints; //Field offset: 0x10
	private static readonly Char[] HttpTrimCharacters; //Field offset: 0x18
	private static RfcChar[] RfcCharMap; //Field offset: 0x20
	private String[] m_CommonHeaders; //Field offset: 0x68
	private int m_NumCommonHeaders; //Field offset: 0x70
	private NameValueCollection m_InnerCollection; //Field offset: 0x78
	private WebHeaderCollectionType m_Type; //Field offset: 0x80

	public virtual String[] AllKeys
	{
		 get { } //Length: 48
	}

	private bool AllowHttpRequestHeader
	{
		private get { } //Length: 64
	}

	internal bool AllowHttpResponseHeader
	{
		internal get { } //Length: 68
	}

	internal string CacheControl
	{
		internal get { } //Length: 172
	}

	internal string ContentLength
	{
		internal get { } //Length: 172
	}

	internal string ContentType
	{
		internal get { } //Length: 172
	}

	public virtual int Count
	{
		 get { } //Length: 48
	}

	internal string Date
	{
		internal get { } //Length: 172
	}

	internal string ETag
	{
		internal get { } //Length: 172
	}

	internal string Expires
	{
		internal get { } //Length: 172
	}

	private NameValueCollection InnerCollection
	{
		private get { } //Length: 168
	}

	public string Item
	{
		 get { } //Length: 232
		 set { } //Length: 248
	}

	public string Item
	{
		 get { } //Length: 308
		 set { } //Length: 472
	}

	public virtual KeysCollection Keys
	{
		 get { } //Length: 48
	}

	internal string LastModified
	{
		internal get { } //Length: 172
	}

	internal string Location
	{
		internal get { } //Length: 168
	}

	internal string ProxyAuthenticate
	{
		internal get { } //Length: 172
	}

	internal string Server
	{
		internal get { } //Length: 172
	}

	internal string SetCookie
	{
		internal get { } //Length: 172
	}

	internal string SetCookie2
	{
		internal get { } //Length: 172
	}

	internal string Via
	{
		internal get { } //Length: 172
	}

	private static WebHeaderCollection() { }

	protected WebHeaderCollection(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	internal WebHeaderCollection(NameValueCollection cc) { }

	internal WebHeaderCollection(WebHeaderCollectionType type) { }

	public WebHeaderCollection() { }

	public void Add(string header) { }

	public virtual void Add(string name, string value) { }

	public void Add(HttpResponseHeader header, string value) { }

	public void Add(HttpRequestHeader header, string value) { }

	internal void AddInternal(string name, string value) { }

	private void AddInternalNotCommon(string name, string value) { }

	protected void AddWithoutValidate(string headerName, string headerValue) { }

	internal static bool AllowMultiValues(string name) { }

	internal void ChangeInternal(string name, string value) { }

	internal static string CheckBadChars(string name, bool isHeaderValue) { }

	internal void CheckUpdate(string name, string value) { }

	public virtual void Clear() { }

	internal static bool ContainsNonAsciiChars(string token) { }

	public virtual string Get(int index) { }

	public virtual string Get(string name) { }

	public virtual String[] get_AllKeys() { }

	private bool get_AllowHttpRequestHeader() { }

	internal bool get_AllowHttpResponseHeader() { }

	internal string get_CacheControl() { }

	internal string get_ContentLength() { }

	internal string get_ContentType() { }

	public virtual int get_Count() { }

	internal string get_Date() { }

	internal string get_ETag() { }

	internal string get_Expires() { }

	private NameValueCollection get_InnerCollection() { }

	public string get_Item(HttpResponseHeader header) { }

	public string get_Item(HttpRequestHeader header) { }

	public virtual KeysCollection get_Keys() { }

	internal string get_LastModified() { }

	internal string get_Location() { }

	internal string get_ProxyAuthenticate() { }

	internal string get_Server() { }

	internal string get_SetCookie() { }

	internal string get_SetCookie2() { }

	internal string get_Via() { }

	internal static string GetAsString(NameValueCollection cc, bool winInetCompat, bool forTrace) { }

	public virtual IEnumerator GetEnumerator() { }

	public virtual string GetKey(int index) { }

	public virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	public virtual String[] GetValues(int index) { }

	public virtual String[] GetValues(string header) { }

	internal virtual bool InternalHasKeys() { }

	public static bool IsRestricted(string headerName, bool response) { }

	public static bool IsRestricted(string headerName) { }

	internal static bool IsValidToken(string token) { }

	private void NormalizeCommonHeaders() { }

	public virtual void OnDeserialization(object sender) { }

	internal DataParseStatus ParseHeaders(Byte[] buffer, int size, ref int unparsed, ref int totalResponseHeadersLength, int maximumResponseHeadersLength, ref WebParseError parseError) { }

	internal DataParseStatus ParseHeadersStrict(Byte[] buffer, int size, ref int unparsed, ref int totalResponseHeadersLength, int maximumResponseHeadersLength, ref WebParseError parseError) { }

	public void Remove(HttpResponseHeader header) { }

	public void Remove(HttpRequestHeader header) { }

	public virtual void Remove(string name) { }

	internal void RemoveInternal(string name) { }

	public virtual void Set(string name, string value) { }

	public void Set(HttpRequestHeader header, string value) { }

	public void Set(HttpResponseHeader header, string value) { }

	public void set_Item(HttpResponseHeader header, string value) { }

	public void set_Item(HttpRequestHeader header, string value) { }

	internal void SetAddVerified(string name, string value) { }

	internal void SetInternal(string name, string value) { }

	internal void SetInternal(HttpResponseHeader header, string value) { }

	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	internal void ThrowOnRestrictedHeader(string headerName) { }

	public Byte[] ToByteArray() { }

	public virtual string ToString() { }

	internal string ToString(bool forTrace) { }

}

