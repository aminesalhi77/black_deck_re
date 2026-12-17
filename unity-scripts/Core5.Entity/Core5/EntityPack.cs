using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Core5;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class EntityPack : IMessage<EntityPack>, IMessage, IEquatable<EntityPack>, IDeepCloneable<EntityPack>, IBufferMessage
{
	private static readonly MessageParser<EntityPack> _parser;

	private UnknownFieldSet _unknownFields;

	public const int MapFieldNumber = 1;

	private static readonly MapField<string, Entity>.Codec _map_map_codec;

	private readonly MapField<string, Entity> map_;

	public IDictionary<string, Entity> Content => null;

	public string Name { get; set; }

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EntityPack> Parser => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<string, Entity> Map => null;

	public void MergePacks(EntityPack entityPack)
	{
	}

	public static EntityPack ReadFromStream(Stream stream)
	{
		return null;
	}

	public static EntityPack ReadFromByteArray(byte[] data)
	{
		return null;
	}

	public void WriteToStream(Stream stream)
	{
	}

	private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
	{
		return null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityPack()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EntityPack(EntityPack other)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EntityPack Clone()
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
	public bool Equals(EntityPack other)
	{
		return false;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public void MergeFrom(EntityPack other)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
	}
}
