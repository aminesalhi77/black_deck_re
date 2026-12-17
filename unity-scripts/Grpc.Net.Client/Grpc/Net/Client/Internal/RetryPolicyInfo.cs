using System;
using System.Collections.Generic;
using Grpc.Core;

namespace Grpc.Net.Client.Internal;

internal sealed class RetryPolicyInfo
{
	public int MaxAttempts { get; set; }

	public TimeSpan InitialBackoff { get; set; }

	public TimeSpan MaxBackoff { get; set; }

	public double BackoffMultiplier { get; set; }

	public List<StatusCode> RetryableStatusCodes { get; set; }
}
