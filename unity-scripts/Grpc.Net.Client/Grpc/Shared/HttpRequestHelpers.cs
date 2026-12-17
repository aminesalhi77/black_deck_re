using System;
using System.Net.Http;

namespace Grpc.Shared;

internal static class HttpRequestHelpers
{
	public static bool HasHttpHandlerType(HttpMessageHandler handler, string handlerTypeName)
	{
		return false;
	}

	public static HttpMessageHandler GetHttpHandlerType(HttpMessageHandler handler, string handlerTypeName)
	{
		return null;
	}

	private static bool IsType(Type type, string handlerTypeName)
	{
		return false;
	}

	public static T GetHttpHandlerType<T>(HttpMessageHandler handler) where T : notnull, HttpMessageHandler
	{
		return null;
	}
}
