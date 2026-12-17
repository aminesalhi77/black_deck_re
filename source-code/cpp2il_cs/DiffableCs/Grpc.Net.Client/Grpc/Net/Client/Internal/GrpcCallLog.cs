namespace Grpc.Net.Client.Internal;

[Nullable(0)]
[NullableContext(1)]
internal static class GrpcCallLog
{
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 1, 2})]
	private static readonly Action<ILogger, MethodType, Uri, Exception> __StartingCallCallback; //Field offset: 0x0
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, Exception> __ResponseHeadersReceivedCallback; //Field offset: 0x8
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 1, 2})]
	private static readonly Action<ILogger, StatusCode, String, Exception> __GrpcStatusErrorCallback; //Field offset: 0x10
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, Exception> __FinishedCallCallback; //Field offset: 0x18
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, TimeSpan, Exception> __StartingDeadlineTimeoutCallback; //Field offset: 0x20
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, Exception> __ErrorStartingCallCallback; //Field offset: 0x28
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, Exception> __DeadlineExceededCallback; //Field offset: 0x30
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, Exception> __CanceledCallCallback; //Field offset: 0x38
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, Exception> __MessageNotReturnedCallback; //Field offset: 0x40
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, Exception> __CallCredentialsNotUsedCallback; //Field offset: 0x48
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, Exception> __ReadingMessageCallback; //Field offset: 0x50
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, Exception> __NoMessageReturnedCallback; //Field offset: 0x58
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 1, 2})]
	private static readonly Action<ILogger, Int32, Type, Exception> __DeserializingMessageCallback; //Field offset: 0x60
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, Exception> __ReceivedMessageCallback; //Field offset: 0x68
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, Exception> __ErrorReadingMessageCallback; //Field offset: 0x70
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, Exception> __SendingMessageCallback; //Field offset: 0x78
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, Exception> __MessageSentCallback; //Field offset: 0x80
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, Exception> __ErrorSendingMessageCallback; //Field offset: 0x88
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 1, 2})]
	private static readonly Action<ILogger, Type, Int32, Exception> __SerializedMessageCallback; //Field offset: 0x90
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 1, 2})]
	private static readonly Action<ILogger, String, Exception> __CompressingMessageCallback; //Field offset: 0x98
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 1, 2})]
	private static readonly Action<ILogger, String, Exception> __DecompressingMessageCallback; //Field offset: 0xA0
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, TimeSpan, Exception> __DeadlineTimeoutTooLongCallback; //Field offset: 0xA8
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, TimeSpan, Exception> __DeadlineTimerRescheduledCallback; //Field offset: 0xB0
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, Exception> __ErrorParsingTrailersCallback; //Field offset: 0xB8
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, Exception> __ErrorExceedingDeadlineCallback; //Field offset: 0xC0
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly Action<ILogger, Exception> __InvalidGrpcStatusInHeaderCallback; //Field offset: 0xC8

	private static GrpcCallLog() { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Warning (3), EventId = 12, EventName = "CallCredentialsNotUsed", Message = "The configured CallCredentials were not used because the call does not use TLS.")]
	public static void CallCredentialsNotUsed(ILogger logger) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Debug (1), EventId = 8, EventName = "CanceledCall", Message = "gRPC call canceled.")]
	public static void CanceledCall(ILogger logger) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Trace (0), EventId = 22, EventName = "CompressingMessage", Message = "Compressing message with '{MessageEncoding}' encoding.")]
	public static void CompressingMessage(ILogger logger, string messageEncoding) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Warning (3), EventId = 7, EventName = "DeadlineExceeded", Message = "gRPC call deadline exceeded.")]
	public static void DeadlineExceeded(ILogger logger) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Debug (1), EventId = 24, EventName = "DeadlineTimeoutTooLong", Message = "Deadline timeout {Timeout} is above maximum allowed timeout of 99999999 seconds. Maximum timeout will be used.")]
	public static void DeadlineTimeoutTooLong(ILogger logger, TimeSpan timeout) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Trace (0), EventId = 25, EventName = "DeadlineTimerRescheduled", Message = "Deadline timer triggered but {Remaining} remaining before deadline exceeded. Deadline timer rescheduled.")]
	public static void DeadlineTimerRescheduled(ILogger logger, TimeSpan remaining) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Trace (0), EventId = 23, EventName = "DecompressingMessage", Message = "Decompressing message with '{MessageEncoding}' encoding.")]
	public static void DecompressingMessage(ILogger logger, string messageEncoding) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Trace (0), EventId = 15, EventName = "DeserializingMessage", Message = "Deserializing {MessageLength} byte message to '{MessageType}'.")]
	public static void DeserializingMessage(ILogger logger, int messageLength, Type messageType) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Error (4), EventId = 27, EventName = "ErrorExceedingDeadline", Message = "Error exceeding deadline.")]
	public static void ErrorExceedingDeadline(ILogger logger, Exception ex) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Error (4), EventId = 26, EventName = "ErrorParsingTrailers", Message = "Error parsing trailers.")]
	public static void ErrorParsingTrailers(ILogger logger, Exception ex) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Information (2), EventId = 17, EventName = "ErrorReadingMessage", Message = "Error reading message.")]
	public static void ErrorReadingMessage(ILogger logger, Exception ex) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Information (2), EventId = 20, EventName = "ErrorSendingMessage", Message = "Error sending message.")]
	public static void ErrorSendingMessage(ILogger logger, Exception ex) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Debug (1), EventId = 6, EventName = "ErrorStartingCall", Message = "Error starting gRPC call.")]
	public static void ErrorStartingCall(ILogger logger) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Debug (1), EventId = 4, EventName = "FinishedCall", Message = "Finished gRPC call.")]
	public static void FinishedCall(ILogger logger) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Information (2), EventId = 3, EventName = "GrpcStatusError", Message = "Call failed with gRPC error status. Status code: '{StatusCode}', Message: '{StatusMessage}'.")]
	public static void GrpcStatusError(ILogger logger, StatusCode statusCode, string statusMessage, Exception debugException) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Error (4), EventId = 28, EventName = "InvalidGrpcStatusInHeader", Message = "Header contains an OK gRPC status. This is invalid for unary or client streaming calls because a status in the header indicates there is no response body. A message in the response body is required for unary and client streaming calls.")]
	public static void InvalidGrpcStatusInHeader(ILogger logger) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Debug (1), EventId = 9, EventName = "MessageNotReturned", Message = "Message not returned from unary or client streaming call.")]
	public static void MessageNotReturned(ILogger logger) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Trace (0), EventId = 19, EventName = "MessageSent", Message = "Message sent.")]
	public static void MessageSent(ILogger logger) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Trace (0), EventId = 14, EventName = "NoMessageReturned", Message = "No message returned.")]
	public static void NoMessageReturned(ILogger logger) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Debug (1), EventId = 13, EventName = "ReadingMessage", Message = "Reading message.")]
	public static void ReadingMessage(ILogger logger) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Trace (0), EventId = 16, EventName = "ReceivedMessage", Message = "Received message.")]
	public static void ReceivedMessage(ILogger logger) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Trace (0), EventId = 2, EventName = "ResponseHeadersReceived", Message = "Response headers received.")]
	public static void ResponseHeadersReceived(ILogger logger) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Debug (1), EventId = 18, EventName = "SendingMessage", Message = "Sending message.")]
	public static void SendingMessage(ILogger logger) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Trace (0), EventId = 21, EventName = "SerializedMessage", Message = "Serialized '{MessageType}' to {MessageLength} byte message.")]
	public static void SerializedMessage(ILogger logger, Type messageType, int messageLength) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Debug (1), EventId = 1, EventName = "StartingCall", Message = "Starting gRPC call. Method type: '{MethodType}', URI: '{Uri}'.")]
	public static void StartingCall(ILogger logger, MethodType methodType, Uri uri) { }

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	[LoggerMessage(Level = LogLevel::Trace (0), EventId = 5, EventName = "StartingDeadlineTimeout", Message = "Starting deadline timeout. Duration: {DeadlineTimeout}.")]
	public static void StartingDeadlineTimeout(ILogger logger, TimeSpan deadlineTimeout) { }

}

