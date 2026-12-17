using System;

namespace Grpc.Net.Client.Internal;

internal interface ISystemClock
{
	DateTime UtcNow { get; }
}
