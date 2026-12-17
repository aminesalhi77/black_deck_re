namespace Grpc.Net.Client.Internal.Retry;

internal enum CommitReason
{
	ResponseHeadersReceived = 0,
	FatalStatusCode = 1,
	ExceededAttemptCount = 2,
	DeadlineExceeded = 3,
	Throttled = 4,
	BufferExceeded = 5,
	PushbackStop = 6,
	UnexpectedError = 7,
	Canceled = 8,
	Drop = 9,
}

