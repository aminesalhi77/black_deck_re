using System;
using System.Collections.Generic;
using Grpc.Core;

namespace Grpc.Net.Client.Internal;

internal sealed class HedgingPolicyInfo
{
	public int MaxAttempts { get; set; }

	public TimeSpan HedgingDelay { get; set; }

	public List<StatusCode> NonFatalStatusCodes { get; set; }
}
