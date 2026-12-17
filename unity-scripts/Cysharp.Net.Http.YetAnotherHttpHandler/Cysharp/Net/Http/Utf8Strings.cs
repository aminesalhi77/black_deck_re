using System;
using System.Net.Http;

namespace Cysharp.Net.Http;

internal static class Utf8Strings
{
	public static class HttpMethods
	{
		public static ReadOnlySpan<byte> Get => default;

		public static ReadOnlySpan<byte> Put => default;

		public static ReadOnlySpan<byte> Post => default;

		public static ReadOnlySpan<byte> Delete => default;

		public static ReadOnlySpan<byte> Head => default;

		public static ReadOnlySpan<byte> Options => default;

		public static ReadOnlySpan<byte> Trace => default;

		public static ReadOnlySpan<byte> Patch => default;

		public static TempUtf8String FromHttpMethod(HttpMethod method)
		{
			return default;
		}
	}

	public static class HttpHeaders
	{
		public static ReadOnlySpan<byte> Accept => default;

		public static ReadOnlySpan<byte> AcceptCharset => default;

		public static ReadOnlySpan<byte> AcceptEncoding => default;

		public static ReadOnlySpan<byte> AcceptLanguage => default;

		public static ReadOnlySpan<byte> AcceptPatch => default;

		public static ReadOnlySpan<byte> AcceptRanges => default;

		public static ReadOnlySpan<byte> AccessControlAllowCredentials => default;

		public static ReadOnlySpan<byte> AccessControlAllowHeaders => default;

		public static ReadOnlySpan<byte> AccessControlAllowMethods => default;

		public static ReadOnlySpan<byte> AccessControlAllowOrigin => default;

		public static ReadOnlySpan<byte> AccessControlExposeHeaders => default;

		public static ReadOnlySpan<byte> AccessControlMaxAge => default;

		public static ReadOnlySpan<byte> Age => default;

		public static ReadOnlySpan<byte> Allow => default;

		public static ReadOnlySpan<byte> AltSvc => default;

		public static ReadOnlySpan<byte> AltUsed => default;

		public static ReadOnlySpan<byte> Authorization => default;

		public static ReadOnlySpan<byte> CacheControl => default;

		public static ReadOnlySpan<byte> Connection => default;

		public static ReadOnlySpan<byte> ContentDisposition => default;

		public static ReadOnlySpan<byte> ContentEncoding => default;

		public static ReadOnlySpan<byte> ContentLanguage => default;

		public static ReadOnlySpan<byte> ContentLength => default;

		public static ReadOnlySpan<byte> ContentLocation => default;

		public static ReadOnlySpan<byte> ContentMD5 => default;

		public static ReadOnlySpan<byte> ContentRange => default;

		public static ReadOnlySpan<byte> ContentSecurityPolicy => default;

		public static ReadOnlySpan<byte> ContentType => default;

		public static ReadOnlySpan<byte> Cookie => default;

		public static ReadOnlySpan<byte> Cookie2 => default;

		public static ReadOnlySpan<byte> Date => default;

		public static ReadOnlySpan<byte> ETag => default;

		public static ReadOnlySpan<byte> Expect => default;

		public static ReadOnlySpan<byte> ExpectCT => default;

		public static ReadOnlySpan<byte> Expires => default;

		public static ReadOnlySpan<byte> From => default;

		public static ReadOnlySpan<byte> GrpcEncoding => default;

		public static ReadOnlySpan<byte> GrpcMessage => default;

		public static ReadOnlySpan<byte> GrpcStatus => default;

		public static ReadOnlySpan<byte> Host => default;

		public static ReadOnlySpan<byte> IfMatch => default;

		public static ReadOnlySpan<byte> IfModifiedSince => default;

		public static ReadOnlySpan<byte> IfNoneMatch => default;

		public static ReadOnlySpan<byte> IfRange => default;

		public static ReadOnlySpan<byte> IfUnmodifiedSince => default;

		public static ReadOnlySpan<byte> KeepAlive => default;

		public static ReadOnlySpan<byte> LastModified => default;

		public static ReadOnlySpan<byte> Link => default;

		public static ReadOnlySpan<byte> Location => default;

		public static ReadOnlySpan<byte> MaxForwards => default;

		public static ReadOnlySpan<byte> Origin => default;

		public static ReadOnlySpan<byte> P3P => default;

		public static ReadOnlySpan<byte> Pragma => default;

		public static ReadOnlySpan<byte> ProxyAuthenticate => default;

		public static ReadOnlySpan<byte> ProxyAuthorization => default;

		public static ReadOnlySpan<byte> ProxyConnection => default;

		public static ReadOnlySpan<byte> ProxySupport => default;

		public static ReadOnlySpan<byte> PublicKeyPins => default;

		public static ReadOnlySpan<byte> Range => default;

		public static ReadOnlySpan<byte> Referer => default;

		public static ReadOnlySpan<byte> ReferrerPolicy => default;

		public static ReadOnlySpan<byte> Refresh => default;

		public static ReadOnlySpan<byte> RetryAfter => default;

		public static ReadOnlySpan<byte> SecWebSocketAccept => default;

		public static ReadOnlySpan<byte> SecWebSocketExtensions => default;

		public static ReadOnlySpan<byte> SecWebSocketKey => default;

		public static ReadOnlySpan<byte> SecWebSocketProtocol => default;

		public static ReadOnlySpan<byte> SecWebSocketVersion => default;

		public static ReadOnlySpan<byte> Server => default;

		public static ReadOnlySpan<byte> ServerTiming => default;

		public static ReadOnlySpan<byte> SetCookie => default;

		public static ReadOnlySpan<byte> SetCookie2 => default;

		public static ReadOnlySpan<byte> StrictTransportSecurity => default;

		public static ReadOnlySpan<byte> TE => default;

		public static ReadOnlySpan<byte> TSV => default;

		public static ReadOnlySpan<byte> Trailer => default;

		public static ReadOnlySpan<byte> TransferEncoding => default;

		public static ReadOnlySpan<byte> Upgrade => default;

		public static ReadOnlySpan<byte> UpgradeInsecureRequests => default;

		public static ReadOnlySpan<byte> UserAgent => default;

		public static ReadOnlySpan<byte> Vary => default;

		public static ReadOnlySpan<byte> Via => default;

		public static ReadOnlySpan<byte> WWWAuthenticate => default;

		public static ReadOnlySpan<byte> Warning => default;

		public static ReadOnlySpan<byte> XAspNetVersion => default;

		public static ReadOnlySpan<byte> XCache => default;

		public static ReadOnlySpan<byte> XContentDuration => default;

		public static ReadOnlySpan<byte> XContentTypeOptions => default;

		public static ReadOnlySpan<byte> XFrameOptions => default;

		public static ReadOnlySpan<byte> XMSEdgeRef => default;

		public static ReadOnlySpan<byte> XPoweredBy => default;

		public static ReadOnlySpan<byte> XRequestID => default;

		public static ReadOnlySpan<byte> XUACompatible => default;

		public static ReadOnlySpan<byte> XXssProtection => default;

		public static (string, bool) FromSpan(ReadOnlySpan<byte> nameBytes)
		{
			return default;
		}
	}
}
