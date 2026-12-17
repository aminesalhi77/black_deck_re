namespace Grpc.Shared;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class HttpRequestHelpers
{

	public static HttpMessageHandler GetHttpHandlerType(HttpMessageHandler handler, string handlerTypeName) { }

	public static T GetHttpHandlerType(HttpMessageHandler handler) { }

	public static bool HasHttpHandlerType(HttpMessageHandler handler, string handlerTypeName) { }

	private static bool IsType(Type type, string handlerTypeName) { }

}

