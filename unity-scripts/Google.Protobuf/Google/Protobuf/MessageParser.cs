using System;
using System.Buffers;
using System.IO;

namespace Google.Protobuf;

public class MessageParser
{
	private readonly Func<IMessage> factory;

	private protected bool DiscardUnknownFields { get; }

	internal ExtensionRegistry Extensions { get; }

	internal MessageParser(Func<IMessage> factory, bool discardUnknownFields, ExtensionRegistry extensions)
	{
	}

	internal IMessage CreateTemplate()
	{
		return null;
	}

	public IMessage ParseFrom(ByteString data)
	{
		return null;
	}
}
public sealed class MessageParser<T> : MessageParser where T : IMessage<T>
{
	private readonly Func<T> factory;

	public MessageParser(Func<T> factory)
		: base(null, discardUnknownFields: false, null)
	{
	}

	internal MessageParser(Func<T> factory, bool discardUnknownFields, ExtensionRegistry extensions)
		: base(null, discardUnknownFields: false, null)
	{
	}

	internal new T CreateTemplate()
	{
		return default;
	}

	public T ParseFrom(byte[] data)
	{
		return default;
	}

	public T ParseFrom(Stream input)
	{
		return default;
	}

	public T ParseFrom(ReadOnlySequence<byte> data)
	{
		return default;
	}

	public MessageParser<T> WithExtensionRegistry(ExtensionRegistry registry)
	{
		return null;
	}
}
