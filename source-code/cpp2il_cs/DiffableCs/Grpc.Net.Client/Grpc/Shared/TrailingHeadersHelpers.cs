namespace Grpc.Shared;

[Extension]
internal static class TrailingHeadersHelpers
{

	[Extension]
	[NullableContext(1)]
	public static HttpHeaders TrailingHeaders(HttpResponseMessage responseMessage) { }

}

