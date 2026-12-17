namespace Grpc.Net.Client.Internal.Retry;

[Nullable(0)]
[NullableContext(1)]
internal static class RetryCallBaseLog
{
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, StatusCode, Int32, Boolean, Exception> __RetryEvaluatedCallback; //Field offset: 0x0
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 1, 2})]
	private static readonly Action<ILogger, String, Exception> __RetryPushbackReceivedCallback; //Field offset: 0x8
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, TimeSpan, Exception> __StartingRetryDelayCallback; //Field offset: 0x10
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, Exception> __ErrorRetryingCallCallback; //Field offset: 0x18
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, Int32, Exception> __SendingBufferedMessagesCallback; //Field offset: 0x20
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, Int32, Int64, Exception> __MessageAddedToBufferCallback; //Field offset: 0x28
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, CommitReason, Exception> __CallCommitedCallback; //Field offset: 0x30
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, Exception> __StartingRetryWorkerCallback; //Field offset: 0x38
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, Exception> __StoppingRetryWorkerCallback; //Field offset: 0x40
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, Int32, Int32, Exception> __MaxAttemptsLimitedCallback; //Field offset: 0x48
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, Exception> __AdditionalCallsBlockedByRetryThrottlingCallback; //Field offset: 0x50
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, Int32, Exception> __StartingAttemptCallback; //Field offset: 0x58
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, Exception> __CanceledRetryCallback; //Field offset: 0x60

	private static RetryCallBaseLog() { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Debug (1), EventId = 11, EventName = "AdditionalCallsBlockedByRetryThrottling", Message = "Additional calls blocked by retry throttling.")]
	internal static void AdditionalCallsBlockedByRetryThrottling(ILogger logger) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Debug (1), EventId = 7, EventName = "CallCommited", Message = "Call commited. Reason: {CommitReason}")]
	internal static void CallCommited(ILogger logger, CommitReason commitReason) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Debug (1), EventId = 13, EventName = "CanceledRetry", Message = "gRPC retry call canceled.")]
	internal static void CanceledRetry(ILogger logger) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Error (4), EventId = 4, EventName = "ErrorRetryingCall", Message = "Error retrying gRPC call.")]
	internal static void ErrorRetryingCall(ILogger logger, Exception ex) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Debug (1), EventId = 10, EventName = "MaxAttemptsLimited", Message = "The method has {ServiceConfigMaxAttempts} attempts specified in the service config. The number of attempts has been limited by channel configuration to {ChannelMaxAttempts}.")]
	internal static void MaxAttemptsLimited(ILogger logger, int serviceConfigMaxAttempts, int channelMaxAttempts) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Trace (0), EventId = 6, EventName = "MessageAddedToBuffer", Message = "Message with {MessageSize} bytes added to the buffer. There are {CallBufferSize} bytes buffered for this call.")]
	internal static void MessageAddedToBuffer(ILogger logger, int messageSize, long callBufferSize) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Debug (1), EventId = 1, EventName = "RetryEvaluated", Message = "Evaluated retry for failed gRPC call. Status code: '{StatusCode}', Attempt: {AttemptCount}, Retry: {WillRetry}")]
	internal static void RetryEvaluated(ILogger logger, StatusCode statusCode, int attemptCount, bool willRetry) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Debug (1), EventId = 2, EventName = "RetryPushbackReceived", Message = "Retry pushback of '{RetryPushback}' received from the failed gRPC call.")]
	internal static void RetryPushbackReceived(ILogger logger, string retryPushback) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Debug (1), EventId = 12, EventName = "StartingAttempt", Message = "Starting attempt {AttemptCount}.")]
	internal static void StartingAttempt(ILogger logger, int AttemptCount) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Trace (0), EventId = 3, EventName = "StartingRetryDelay", Message = "Starting retry delay of {DelayDuration}.")]
	internal static void StartingRetryDelay(ILogger logger, TimeSpan delayDuration) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Trace (0), EventId = 8, EventName = "StartingRetryWorker", Message = "Starting retry worker.")]
	internal static void StartingRetryWorker(ILogger logger) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Trace (0), EventId = 9, EventName = "StoppingRetryWorker", Message = "Stopping retry worker.")]
	internal static void StoppingRetryWorker(ILogger logger) { }

}

