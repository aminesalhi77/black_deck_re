namespace Google.Protobuf;

public sealed class InvalidProtocolBufferException : IOException
{

	internal InvalidProtocolBufferException(string message) { }

	internal InvalidProtocolBufferException(string message, Exception innerException) { }

	internal static InvalidProtocolBufferException InvalidEndTag() { }

	internal static InvalidProtocolBufferException InvalidTag() { }

	internal static InvalidProtocolBufferException InvalidUtf8(Exception innerException) { }

	internal static InvalidProtocolBufferException InvalidWireType() { }

	internal static InvalidProtocolBufferException MalformedVarint() { }

	internal static InvalidProtocolBufferException MoreDataAvailable() { }

	internal static InvalidProtocolBufferException NegativeSize() { }

	internal static InvalidProtocolBufferException RecursionLimitExceeded() { }

	internal static InvalidProtocolBufferException SizeLimitExceeded() { }

	internal static InvalidProtocolBufferException TruncatedMessage() { }

}

