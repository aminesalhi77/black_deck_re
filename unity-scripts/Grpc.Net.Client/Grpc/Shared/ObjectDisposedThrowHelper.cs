using System;
using System.Diagnostics.CodeAnalysis;

namespace Grpc.Shared;

internal static class ObjectDisposedThrowHelper
{
	public static void ThrowIf([DoesNotReturnIf(true)] bool condition, Type type)
	{
	}

	[DoesNotReturn]
	private static void ThrowObjectDisposedException(Type? type)
	{
	}
}
