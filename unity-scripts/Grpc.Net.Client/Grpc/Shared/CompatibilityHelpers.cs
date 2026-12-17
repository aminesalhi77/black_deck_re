using System;
using System.Threading;
using System.Threading.Tasks;

namespace Grpc.Shared;

internal static class CompatibilityHelpers
{
	public static bool IsCompletedSuccessfully(this Task task)
	{
		return false;
	}

	public static int IndexOf(string s, char value, StringComparison comparisonType)
	{
		return 0;
	}

	public static CancellationTokenRegistration RegisterWithCancellationTokenCallback(CancellationToken cancellationToken, Action<object?, CancellationToken> callback, object? state)
	{
		return default;
	}

	public static Task<T> AwaitWithYieldAsync<T>(Task<T> callTask) where T : notnull
	{
		return null;
	}
}
