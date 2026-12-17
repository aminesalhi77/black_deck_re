namespace Grpc.Net.Client.Internal;

internal sealed class MethodConfigInfo
{
	public RetryPolicyInfo? RetryPolicy { get; set; }

	public HedgingPolicyInfo? HedgingPolicy { get; set; }
}
