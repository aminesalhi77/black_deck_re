using System.Collections;
using System.Security;

namespace System.Net;

internal static class UnsafeNclNativeMethods
{
	internal static class HttpApi
	{
		internal static class HTTP_REQUEST_HEADER_ID
		{
			private static string[] m_Strings;

			internal static string ToString(int position)
			{
				return null;
			}
		}

		internal static class HTTP_RESPONSE_HEADER_ID
		{
			private static Hashtable m_Hashtable;

			static HTTP_RESPONSE_HEADER_ID()
			{
			}

			internal static int IndexOfKnownHeader(string HeaderName)
			{
				return 0;
			}

			internal static string ToString(int position)
			{
				return null;
			}
		}

		internal enum Enum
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
			HttpHeaderMaximum = 41
		}

		private const int HttpHeaderRequestMaximum = 41;

		private const int HttpHeaderResponseMaximum = 30;

		private static string[] m_Strings;
	}

	internal static class SecureStringHelper
	{
		internal static string CreateString(SecureString secureString)
		{
			return null;
		}

		internal static SecureString CreateSecureString(string plainString)
		{
			return null;
		}
	}
}
