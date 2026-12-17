using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Grpc.Shared;

internal static class ArgumentNullThrowHelper
{
	public static void ThrowIfNull([NotNull] object? argument, [CallerArgumentExpression("argument")] string? paramName = null)
	{
	}

	[DoesNotReturn]
	internal static void Throw(string? paramName)
	{
	}
}
