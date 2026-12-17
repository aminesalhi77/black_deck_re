namespace Cysharp.Net.Http.Shims;

[Extension]
internal static class TrailingHeadersShim
{

	[Extension]
	[NullableContext(1)]
	public static HttpHeaders TrailingHeaders(HttpResponseMessage response) { }

}

