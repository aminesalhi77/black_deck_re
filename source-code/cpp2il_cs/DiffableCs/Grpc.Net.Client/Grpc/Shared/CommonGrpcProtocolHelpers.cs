namespace Grpc.Shared;

[Nullable(0)]
[NullableContext(1)]
internal static class CommonGrpcProtocolHelpers
{
	public static readonly Task<Boolean> TrueTask; //Field offset: 0x0
	public static readonly Task<Boolean> FalseTask; //Field offset: 0x8
	private static readonly int TimerEpsilonMilliseconds; //Field offset: 0x10

	private static CommonGrpcProtocolHelpers() { }

	private static string BuildErrorMessage(Exception ex) { }

	public static string ConvertToRpcExceptionMessage(Exception ex) { }

	public static long GetTimerDueTime(TimeSpan timeout, long maxTimerDueTime) { }

	public static bool IsContentType(string contentType, string s) { }

}

