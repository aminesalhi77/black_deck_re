using System;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;

namespace Grpc.Shared;

internal static class HttpHandlerFactory
{
	public static bool TryCreatePrimaryHandler([NotNullWhen(true)] out HttpMessageHandler? primaryHandler)
	{
		primaryHandler = null;
		return false;
	}

	public static Exception CreateUnsupportedHandlerException()
	{
		return null;
	}
}
