namespace System.Net;

internal static class UnsafeNclNativeMethods
{
	public static class HttpApi
	{
		public enum Enum
		{
			HttpHeaderCacheControl = 0,
			HttpHeaderConnection = 1,
			HttpHeaderDate = 2,
			HttpHeaderKeepAlive = 3,
			HttpHeaderPragma = 4,
			HttpHeaderTrailer = 5,
			HttpHeaderTransferEncoding = 6,
			HttpHeaderUpgrade = 7,
			HttpHeaderVia = 8,
			HttpHeaderWarning = 9,
			HttpHeaderAllow = 10,
			HttpHeaderContentLength = 11,
			HttpHeaderContentType = 12,
			HttpHeaderContentEncoding = 13,
			HttpHeaderContentLanguage = 14,
			HttpHeaderContentLocation = 15,
			HttpHeaderContentMd5 = 16,
			HttpHeaderContentRange = 17,
			HttpHeaderExpires = 18,
			HttpHeaderLastModified = 19,
			HttpHeaderAcceptRanges = 20,
			HttpHeaderAge = 21,
			HttpHeaderEtag = 22,
			HttpHeaderLocation = 23,
			HttpHeaderProxyAuthenticate = 24,
			HttpHeaderRetryAfter = 25,
			HttpHeaderServer = 26,
			HttpHeaderSetCookie = 27,
			HttpHeaderVary = 28,
			HttpHeaderWwwAuthenticate = 29,
			HttpHeaderResponseMaximum = 30,
			HttpHeaderMaximum = 41,
		}

		public static class HTTP_REQUEST_HEADER_ID
		{
			private static String[] m_Strings; //Field offset: 0x0

			private static HTTP_REQUEST_HEADER_ID() { }

			internal static string ToString(int position) { }

		}

		public static class HTTP_RESPONSE_HEADER_ID
		{
			private static Hashtable m_Hashtable; //Field offset: 0x0

			private static HTTP_RESPONSE_HEADER_ID() { }

			internal static int IndexOfKnownHeader(string HeaderName) { }

			internal static string ToString(int position) { }

		}

		private const int HttpHeaderRequestMaximum = 41; //Field offset: 0x0
		private const int HttpHeaderResponseMaximum = 30; //Field offset: 0x0
		private static String[] m_Strings; //Field offset: 0x0

		private static HttpApi() { }

	}

	public static class SecureStringHelper
	{

		internal static SecureString CreateSecureString(string plainString) { }

		internal static string CreateString(SecureString secureString) { }

	}


}

