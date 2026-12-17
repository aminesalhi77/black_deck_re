namespace Grpc.Shared;

internal static class HttpHandlerFactory
{

	[NullableContext(1)]
	public static Exception CreateUnsupportedHandlerException() { }

	[NullableContext(2)]
	public static bool TryCreatePrimaryHandler(out HttpMessageHandler primaryHandler) { }

}

