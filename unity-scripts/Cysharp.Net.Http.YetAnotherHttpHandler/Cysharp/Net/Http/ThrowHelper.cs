using System.Diagnostics.CodeAnalysis;

namespace Cysharp.Net.Http;

internal static class ThrowHelper
{
	public static void ThrowOperationCanceledException()
	{
	}

	public unsafe static void ThrowIfFailed(YahaNativeContext* ctx, YahaNativeRequestContext* reqCtx, [DoesNotReturnIf(false)] bool result)
	{
	}
}
