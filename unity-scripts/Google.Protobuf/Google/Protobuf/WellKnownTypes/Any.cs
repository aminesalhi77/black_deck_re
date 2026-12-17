using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Reflection;

namespace Google.Protobuf.WellKnownTypes;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class Any : IMessage<Any>, IMessage, IEquatable<Any>, IDeepCloneable<Any>, IBufferMessage
{
	private static readonly MessageParser<Any> _parser;

	private UnknownFieldSet _unknownFields;

	private string typeUrl_;

	private ByteString value_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Any> Parser => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string TypeUrl
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ByteString Value
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
	{
		return null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public Any()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Any(Any other)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Any Clone()
	{
		return null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return false;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(Any other)
	{
		return false;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 0;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(Any other)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
	}

	private static string GetTypeUrl(MessageDescriptor descriptor, string prefix)
	{
		return null;
	}

	public static string GetTypeName(string typeUrl)
	{
		return null;
	}

	public bool Is(MessageDescriptor descriptor)
	{
		return false;
	}

	public T Unpack<T>() where T : IMessage, new()
	{
		return default;
	}

	public bool TryUnpack<T>(out T result) where T : IMessage, new()
	{
		result = default;
		return false;
	}

	public IMessage Unpack(TypeRegistry registry)
	{
		return null;
	}

	public static Any Pack(IMessage message)
	{
		return null;
	}

	public static Any Pack(IMessage message, string typeUrlPrefix)
	{
		return null;
	}
}
