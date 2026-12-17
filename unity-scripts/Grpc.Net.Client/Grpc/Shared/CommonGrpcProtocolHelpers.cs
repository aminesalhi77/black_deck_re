using System;
using System.Threading.Tasks;

namespace Grpc.Shared;

internal static class CommonGrpcProtocolHelpers
{
	public static readonly Task<bool> TrueTask;

	public static readonly Task<bool> FalseTask;

	private static readonly int TimerEpsilonMilliseconds;

	public static long GetTimerDueTime(TimeSpan timeout, long maxTimerDueTime)
	{
		return 0L;
	}

	public static bool IsContentType(string contentType, string? s)
	{
		return false;
	}

	public static string ConvertToRpcExceptionMessage(Exception ex)
	{
		return null;
	}

	private static string BuildErrorMessage(Exception ex)
	{
		return null;
	}
}
