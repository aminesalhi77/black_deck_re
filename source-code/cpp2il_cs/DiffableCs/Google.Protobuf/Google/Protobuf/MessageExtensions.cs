namespace Google.Protobuf;

[Extension]
public static class MessageExtensions
{

	[Extension]
	public static void MergeFrom(IMessage message, ByteString data) { }

	[Extension]
	internal static void MergeFrom(IMessage message, Byte[] data, bool discardUnknownFields, ExtensionRegistry registry) { }

	[Extension]
	internal static void MergeFrom(IMessage message, ByteString data, bool discardUnknownFields, ExtensionRegistry registry) { }

	[Extension]
	internal static void MergeFrom(IMessage message, Stream input, bool discardUnknownFields, ExtensionRegistry registry) { }

	[Extension]
	internal static void MergeFrom(IMessage message, ReadOnlySequence<Byte> data, bool discardUnknownFields, ExtensionRegistry registry) { }

	[Extension]
	public static Byte[] ToByteArray(IMessage message) { }

	[Extension]
	public static ByteString ToByteString(IMessage message) { }

	[Extension]
	public static void WriteTo(IMessage message, IBufferWriter<Byte> output) { }

}

