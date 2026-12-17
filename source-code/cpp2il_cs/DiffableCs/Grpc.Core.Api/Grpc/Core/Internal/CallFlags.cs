namespace Grpc.Core.Internal;

[Flags]
internal enum CallFlags
{
	IdempotentRequest = 16,
	WaitForReady = 32,
	CacheableRequest = 64,
}

