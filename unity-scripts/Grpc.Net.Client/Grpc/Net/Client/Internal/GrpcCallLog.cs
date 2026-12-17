using System;
using System.CodeDom.Compiler;
using Grpc.Core;
using Microsoft.Extensions.Logging;

namespace Grpc.Net.Client.Internal;

internal static class GrpcCallLog
{
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, MethodType, Uri, Exception?> __StartingCallCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, Exception?> __ResponseHeadersReceivedCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, StatusCode, string, Exception?> __GrpcStatusErrorCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, Exception?> __FinishedCallCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, TimeSpan, Exception?> __StartingDeadlineTimeoutCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, Exception?> __ErrorStartingCallCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, Exception?> __DeadlineExceededCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, Exception?> __CanceledCallCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, Exception?> __MessageNotReturnedCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, Exception?> __CallCredentialsNotUsedCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, Exception?> __ReadingMessageCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, Exception?> __NoMessageReturnedCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, int, Type, Exception?> __DeserializingMessageCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, Exception?> __ReceivedMessageCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, Exception?> __ErrorReadingMessageCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, Exception?> __SendingMessageCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, Exception?> __MessageSentCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, Exception?> __ErrorSendingMessageCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, Type, int, Exception?> __SerializedMessageCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, string, Exception?> __CompressingMessageCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, string, Exception?> __DecompressingMessageCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, TimeSpan, Exception?> __DeadlineTimeoutTooLongCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, TimeSpan, Exception?> __DeadlineTimerRescheduledCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, Exception?> __ErrorParsingTrailersCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, Exception?> __ErrorExceedingDeadlineCallback;

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, Exception?> __InvalidGrpcStatusInHeaderCallback;

	[LoggerMessage(Level = LogLevel.Debug, EventId = 1, EventName = "StartingCall", Message = "Starting gRPC call. Method type: '{MethodType}', URI: '{Uri}'.")]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	public static void StartingCall(ILogger logger, MethodType methodType, Uri uri)
	{
	}

	[LoggerMessage(Level = LogLevel.Trace, EventId = 2, EventName = "ResponseHeadersReceived", Message = "Response headers received.")]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	public static void ResponseHeadersReceived(ILogger logger)
	{
	}

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel.Information, EventId = 3, EventName = "GrpcStatusError", Message = "Call failed with gRPC error status. Status code: '{StatusCode}', Message: '{StatusMessage}'.")]
	public static void GrpcStatusError(ILogger logger, StatusCode statusCode, string statusMessage, Exception? debugException)
	{
	}

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel.Debug, EventId = 4, EventName = "FinishedCall", Message = "Finished gRPC call.")]
	public static void FinishedCall(ILogger logger)
	{
	}

	[LoggerMessage(Level = LogLevel.Trace, EventId = 5, EventName = "StartingDeadlineTimeout", Message = "Starting deadline timeout. Duration: {DeadlineTimeout}.")]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	public static void StartingDeadlineTimeout(ILogger logger, TimeSpan deadlineTimeout)
	{
	}

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel.Debug, EventId = 6, EventName = "ErrorStartingCall", Message = "Error starting gRPC call.")]
	public static void ErrorStartingCall(ILogger logger)
	{
	}

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel.Warning, EventId = 7, EventName = "DeadlineExceeded", Message = "gRPC call deadline exceeded.")]
	public static void DeadlineExceeded(ILogger logger)
	{
	}

	[LoggerMessage(Level = LogLevel.Debug, EventId = 8, EventName = "CanceledCall", Message = "gRPC call canceled.")]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	public static void CanceledCall(ILogger logger)
	{
	}

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel.Debug, EventId = 9, EventName = "MessageNotReturned", Message = "Message not returned from unary or client streaming call.")]
	public static void MessageNotReturned(ILogger logger)
	{
	}

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel.Warning, EventId = 12, EventName = "CallCredentialsNotUsed", Message = "The configured CallCredentials were not used because the call does not use TLS.")]
	public static void CallCredentialsNotUsed(ILogger logger)
	{
	}

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel.Debug, EventId = 13, EventName = "ReadingMessage", Message = "Reading message.")]
	public static void ReadingMessage(ILogger logger)
	{
	}

	[LoggerMessage(Level = LogLevel.Trace, EventId = 14, EventName = "NoMessageReturned", Message = "No message returned.")]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	public static void NoMessageReturned(ILogger logger)
	{
	}

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel.Trace, EventId = 15, EventName = "DeserializingMessage", Message = "Deserializing {MessageLength} byte message to '{MessageType}'.")]
	public static void DeserializingMessage(ILogger logger, int messageLength, Type messageType)
	{
	}

	[LoggerMessage(Level = LogLevel.Trace, EventId = 16, EventName = "ReceivedMessage", Message = "Received message.")]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	public static void ReceivedMessage(ILogger logger)
	{
	}

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel.Information, EventId = 17, EventName = "ErrorReadingMessage", Message = "Error reading message.")]
	public static void ErrorReadingMessage(ILogger logger, Exception ex)
	{
	}

	[LoggerMessage(Level = LogLevel.Debug, EventId = 18, EventName = "SendingMessage", Message = "Sending message.")]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	public static void SendingMessage(ILogger logger)
	{
	}

	[LoggerMessage(Level = LogLevel.Trace, EventId = 19, EventName = "MessageSent", Message = "Message sent.")]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	public static void MessageSent(ILogger logger)
	{
	}

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel.Information, EventId = 20, EventName = "ErrorSendingMessage", Message = "Error sending message.")]
	public static void ErrorSendingMessage(ILogger logger, Exception ex)
	{
	}

	[LoggerMessage(Level = LogLevel.Trace, EventId = 21, EventName = "SerializedMessage", Message = "Serialized '{MessageType}' to {MessageLength} byte message.")]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	public static void SerializedMessage(ILogger logger, Type messageType, int messageLength)
	{
	}

	[LoggerMessage(Level = LogLevel.Trace, EventId = 22, EventName = "CompressingMessage", Message = "Compressing message with '{MessageEncoding}' encoding.")]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	public static void CompressingMessage(ILogger logger, string messageEncoding)
	{
	}

	[LoggerMessage(Level = LogLevel.Trace, EventId = 23, EventName = "DecompressingMessage", Message = "Decompressing message with '{MessageEncoding}' encoding.")]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	public static void DecompressingMessage(ILogger logger, string messageEncoding)
	{
	}

	[LoggerMessage(Level = LogLevel.Debug, EventId = 24, EventName = "DeadlineTimeoutTooLong", Message = "Deadline timeout {Timeout} is above maximum allowed timeout of 99999999 seconds. Maximum timeout will be used.")]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	public static void DeadlineTimeoutTooLong(ILogger logger, TimeSpan timeout)
	{
	}

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel.Trace, EventId = 25, EventName = "DeadlineTimerRescheduled", Message = "Deadline timer triggered but {Remaining} remaining before deadline exceeded. Deadline timer rescheduled.")]
	public static void DeadlineTimerRescheduled(ILogger logger, TimeSpan remaining)
	{
	}

	[LoggerMessage(Level = LogLevel.Error, EventId = 26, EventName = "ErrorParsingTrailers", Message = "Error parsing trailers.")]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	public static void ErrorParsingTrailers(ILogger logger, Exception ex)
	{
	}

	[LoggerMessage(Level = LogLevel.Error, EventId = 27, EventName = "ErrorExceedingDeadline", Message = "Error exceeding deadline.")]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	public static void ErrorExceedingDeadline(ILogger logger, Exception ex)
	{
	}

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel.Error, EventId = 28, EventName = "InvalidGrpcStatusInHeader", Message = "Header contains an OK gRPC status. This is invalid for unary or client streaming calls because a status in the header indicates there is no response body. A message in the response body is required for unary and client streaming calls.")]
	public static void InvalidGrpcStatusInHeader(ILogger logger)
	{
	}
}
