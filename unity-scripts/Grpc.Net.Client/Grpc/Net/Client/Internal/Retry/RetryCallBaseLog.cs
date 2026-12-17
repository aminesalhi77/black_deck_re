using System;
using System.CodeDom.Compiler;
using Grpc.Core;
using Microsoft.Extensions.Logging;

namespace Grpc.Net.Client.Internal.Retry;

internal static class RetryCallBaseLog
{
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, StatusCode, int, bool, Exception?> __RetryEvaluatedCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, string, Exception?> __RetryPushbackReceivedCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, TimeSpan, Exception?> __StartingRetryDelayCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, Exception?> __ErrorRetryingCallCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, int, Exception?> __SendingBufferedMessagesCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, int, long, Exception?> __MessageAddedToBufferCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, CommitReason, Exception?> __CallCommitedCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, Exception?> __StartingRetryWorkerCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, Exception?> __StoppingRetryWorkerCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, int, int, Exception?> __MaxAttemptsLimitedCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, Exception?> __AdditionalCallsBlockedByRetryThrottlingCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, int, Exception?> __StartingAttemptCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, Exception?> __CanceledRetryCallback;

	[LoggerMessage(Level = LogLevel.Debug, EventId = 1, EventName = "RetryEvaluated", Message = "Evaluated retry for failed gRPC call. Status code: '{StatusCode}', Attempt: {AttemptCount}, Retry: {WillRetry}")]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	internal static void RetryEvaluated(ILogger logger, StatusCode statusCode, int attemptCount, bool willRetry)
	{
	}

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel.Debug, EventId = 2, EventName = "RetryPushbackReceived", Message = "Retry pushback of '{RetryPushback}' received from the failed gRPC call.")]
	internal static void RetryPushbackReceived(ILogger logger, string retryPushback)
	{
	}

	[LoggerMessage(Level = LogLevel.Trace, EventId = 3, EventName = "StartingRetryDelay", Message = "Starting retry delay of {DelayDuration}.")]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	internal static void StartingRetryDelay(ILogger logger, TimeSpan delayDuration)
	{
	}

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel.Error, EventId = 4, EventName = "ErrorRetryingCall", Message = "Error retrying gRPC call.")]
	internal static void ErrorRetryingCall(ILogger logger, Exception ex)
	{
	}

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel.Trace, EventId = 6, EventName = "MessageAddedToBuffer", Message = "Message with {MessageSize} bytes added to the buffer. There are {CallBufferSize} bytes buffered for this call.")]
	internal static void MessageAddedToBuffer(ILogger logger, int messageSize, long callBufferSize)
	{
	}

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel.Debug, EventId = 7, EventName = "CallCommited", Message = "Call commited. Reason: {CommitReason}")]
	internal static void CallCommited(ILogger logger, CommitReason commitReason)
	{
	}

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel.Trace, EventId = 8, EventName = "StartingRetryWorker", Message = "Starting retry worker.")]
	internal static void StartingRetryWorker(ILogger logger)
	{
	}

	[LoggerMessage(Level = LogLevel.Trace, EventId = 9, EventName = "StoppingRetryWorker", Message = "Stopping retry worker.")]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	internal static void StoppingRetryWorker(ILogger logger)
	{
	}

	[LoggerMessage(Level = LogLevel.Debug, EventId = 10, EventName = "MaxAttemptsLimited", Message = "The method has {ServiceConfigMaxAttempts} attempts specified in the service config. The number of attempts has been limited by channel configuration to {ChannelMaxAttempts}.")]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	internal static void MaxAttemptsLimited(ILogger logger, int serviceConfigMaxAttempts, int channelMaxAttempts)
	{
	}

	[LoggerMessage(Level = LogLevel.Debug, EventId = 11, EventName = "AdditionalCallsBlockedByRetryThrottling", Message = "Additional calls blocked by retry throttling.")]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	internal static void AdditionalCallsBlockedByRetryThrottling(ILogger logger)
	{
	}

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel.Debug, EventId = 12, EventName = "StartingAttempt", Message = "Starting attempt {AttemptCount}.")]
	internal static void StartingAttempt(ILogger logger, int AttemptCount)
	{
	}

	[LoggerMessage(Level = LogLevel.Debug, EventId = 13, EventName = "CanceledRetry", Message = "gRPC retry call canceled.")]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	internal static void CanceledRetry(ILogger logger)
	{
	}
}
