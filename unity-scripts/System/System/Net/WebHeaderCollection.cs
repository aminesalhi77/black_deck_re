using System.Collections;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Net;

[Serializable]
[ComVisible(true)]
public class WebHeaderCollection : NameValueCollection, ISerializable
{
	internal static class HeaderEncoding
	{
		internal static string GetString(byte[] bytes, int byteIndex, int byteCount)
		{
			return null;
		}

		internal unsafe static string GetString(byte* pBytes, int byteCount)
		{
			return null;
		}

		internal static int GetByteCount(string myString)
		{
			return 0;
		}

		internal static void GetBytes(string myString, int charIndex, int charCount, byte[] bytes, int byteIndex)
		{
		}

		internal static byte[] GetBytes(string myString)
		{
			return null;
		}

		[FriendAccessAllowed]
		internal static string DecodeUtf8FromString(string input)
		{
			return null;
		}
	}

	private enum RfcChar : byte
	{
		High = 0,
		Reg = 1,
		Ctl = 2,
		CR = 3,
		LF = 4,
		WS = 5,
		Colon = 6,
		Delim = 7
	}

	private const int ApproxAveHeaderLineSize = 30;

	private const int ApproxHighAvgNumHeaders = 16;

	private static readonly HeaderInfoTable HInfo;

	private string[] m_CommonHeaders;

	private int m_NumCommonHeaders;

	private static readonly string[] s_CommonHeaderNames;

	private static readonly sbyte[] s_CommonHeaderHints;

	private const int c_AcceptRanges = 0;

	private const int c_ContentLength = 1;

	private const int c_CacheControl = 2;

	private const int c_ContentType = 3;

	private const int c_Date = 4;

	private const int c_Expires = 5;

	private const int c_ETag = 6;

	private const int c_LastModified = 7;

	private const int c_Location = 8;

	private const int c_ProxyAuthenticate = 9;

	private const int c_P3P = 10;

	private const int c_SetCookie2 = 11;

	private const int c_SetCookie = 12;

	private const int c_Server = 13;

	private const int c_Via = 14;

	private const int c_WwwAuthenticate = 15;

	private const int c_XAspNetVersion = 16;

	private const int c_XPoweredBy = 17;

	private NameValueCollection m_InnerCollection;

	private WebHeaderCollectionType m_Type;

	private static readonly char[] HttpTrimCharacters;

	private static RfcChar[] RfcCharMap;

	internal string ContentLength => null;

	internal string CacheControl => null;

	internal string ContentType => null;

	internal string Date => null;

	internal string Expires => null;

	internal string ETag => null;

	internal string LastModified => null;

	internal string Location => null;

	internal string ProxyAuthenticate => null;

	internal string SetCookie2 => null;

	internal string SetCookie => null;

	internal string Server => null;

	internal string Via => null;

	private NameValueCollection InnerCollection => null;

	private bool AllowHttpRequestHeader => false;

	internal bool AllowHttpResponseHeader => false;

	public string this[HttpRequestHeader header]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string this[HttpResponseHeader header]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override int Count => 0;

	public override KeysCollection Keys => null;

	public override string[] AllKeys => null;

	private void NormalizeCommonHeaders()
	{
	}

	internal static bool AllowMultiValues(string name)
	{
		return false;
	}

	public void Add(HttpRequestHeader header, string value)
	{
	}

	public void Add(HttpResponseHeader header, string value)
	{
	}

	public void Set(HttpRequestHeader header, string value)
	{
	}

	public void Set(HttpResponseHeader header, string value)
	{
	}

	internal void SetInternal(HttpResponseHeader header, string value)
	{
	}

	public void Remove(HttpRequestHeader header)
	{
	}

	public void Remove(HttpResponseHeader header)
	{
	}

	protected void AddWithoutValidate(string headerName, string headerValue)
	{
	}

	internal void SetAddVerified(string name, string value)
	{
	}

	internal void AddInternal(string name, string value)
	{
	}

	internal void ChangeInternal(string name, string value)
	{
	}

	internal void RemoveInternal(string name)
	{
	}

	internal void CheckUpdate(string name, string value)
	{
	}

	private void AddInternalNotCommon(string name, string value)
	{
	}

	internal static string CheckBadChars(string name, bool isHeaderValue)
	{
		return null;
	}

	internal static bool IsValidToken(string token)
	{
		return false;
	}

	internal static bool ContainsNonAsciiChars(string token)
	{
		return false;
	}

	internal void ThrowOnRestrictedHeader(string headerName)
	{
	}

	public override void Add(string name, string value)
	{
	}

	public void Add(string header)
	{
	}

	public override void Set(string name, string value)
	{
	}

	internal void SetInternal(string name, string value)
	{
	}

	public override void Remove(string name)
	{
	}

	public override string[] GetValues(string header)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	internal string ToString(bool forTrace)
	{
		return null;
	}

	internal static string GetAsString(NameValueCollection cc, bool winInetCompat, bool forTrace)
	{
		return null;
	}

	public byte[] ToByteArray()
	{
		return null;
	}

	public static bool IsRestricted(string headerName)
	{
		return false;
	}

	public static bool IsRestricted(string headerName, bool response)
	{
		return false;
	}

	public WebHeaderCollection()
	{
	}

	internal WebHeaderCollection(WebHeaderCollectionType type)
	{
	}

	internal WebHeaderCollection(NameValueCollection cc)
	{
	}

	protected WebHeaderCollection(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	public override void OnDeserialization(object sender)
	{
	}

	public override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	internal DataParseStatus ParseHeaders(byte[] buffer, int size, ref int unparsed, ref int totalResponseHeadersLength, int maximumResponseHeadersLength, ref WebParseError parseError)
	{
		return DataParseStatus.NeedMoreData;
	}

	internal DataParseStatus ParseHeadersStrict(byte[] buffer, int size, ref int unparsed, ref int totalResponseHeadersLength, int maximumResponseHeadersLength, ref WebParseError parseError)
	{
		return DataParseStatus.NeedMoreData;
	}

	void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	public override string Get(string name)
	{
		return null;
	}

	public override IEnumerator GetEnumerator()
	{
		return null;
	}

	internal override bool InternalHasKeys()
	{
		return false;
	}

	public override string Get(int index)
	{
		return null;
	}

	public override string[] GetValues(int index)
	{
		return null;
	}

	public override string GetKey(int index)
	{
		return null;
	}

	public override void Clear()
	{
	}
}
