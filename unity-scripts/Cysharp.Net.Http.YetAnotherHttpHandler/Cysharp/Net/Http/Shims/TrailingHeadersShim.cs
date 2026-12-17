using System.Net.Http;
using System.Net.Http.Headers;

namespace Cysharp.Net.Http.Shims;

internal static class TrailingHeadersShim
{
	public static HttpHeaders TrailingHeaders(this HttpResponseMessage response)
	{
		return null;
	}
}
