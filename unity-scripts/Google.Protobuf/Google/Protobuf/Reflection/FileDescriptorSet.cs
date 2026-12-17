using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class FileDescriptorSet : IExtendableMessage<FileDescriptorSet>, IMessage<FileDescriptorSet>, IMessage, IEquatable<FileDescriptorSet>, IDeepCloneable<FileDescriptorSet>, IBufferMessage
{
	private static readonly MessageParser<FileDescriptorSet> _parser;

	private UnknownFieldSet _unknownFields;

	internal ExtensionSet<FileDescriptorSet> _extensions;

	private static readonly FieldCodec<FileDescriptorProto> _repeated_file_codec;

	private readonly RepeatedField<FileDescriptorProto> file_;

	private ExtensionSet<FileDescriptorSet> _Extensions => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FileDescriptorSet> Parser => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<FileDescriptorProto> File => null;

	private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
	{
		return null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FileDescriptorSet()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FileDescriptorSet(FileDescriptorSet other)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FileDescriptorSet Clone()
	{
		return null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FileDescriptorSet other)
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		return 0;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		return 0;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FileDescriptorSet other)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
	}

	public TValue GetExtension<TValue>(Extension<FileDescriptorSet, TValue> extension)
	{
		return default;
	}

	public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<FileDescriptorSet, TValue> extension)
	{
		return null;
	}

	public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<FileDescriptorSet, TValue> extension)
	{
		return null;
	}

	public void SetExtension<TValue>(Extension<FileDescriptorSet, TValue> extension, TValue value)
	{
	}

	public bool HasExtension<TValue>(Extension<FileDescriptorSet, TValue> extension)
	{
		return false;
	}

	public void ClearExtension<TValue>(Extension<FileDescriptorSet, TValue> extension)
	{
	}

	public void ClearExtension<TValue>(RepeatedExtension<FileDescriptorSet, TValue> extension)
	{
	}
}
