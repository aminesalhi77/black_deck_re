using System;
using System.CodeDom.Compiler;
using System.Diagnostics;

namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class FieldDescriptorProto : IMessage<FieldDescriptorProto>, IMessage, IEquatable<FieldDescriptorProto>, IDeepCloneable<FieldDescriptorProto>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class Types
	{
		public enum Type
		{
			[OriginalName("TYPE_DOUBLE")]
			Double = 1,
			[OriginalName("TYPE_FLOAT")]
			Float = 2,
			[OriginalName("TYPE_INT64")]
			Int64 = 3,
			[OriginalName("TYPE_UINT64")]
			Uint64 = 4,
			[OriginalName("TYPE_INT32")]
			Int32 = 5,
			[OriginalName("TYPE_FIXED64")]
			Fixed64 = 6,
			[OriginalName("TYPE_FIXED32")]
			Fixed32 = 7,
			[OriginalName("TYPE_BOOL")]
			Bool = 8,
			[OriginalName("TYPE_STRING")]
			String = 9,
			[OriginalName("TYPE_GROUP")]
			Group = 10,
			[OriginalName("TYPE_MESSAGE")]
			Message = 11,
			[OriginalName("TYPE_BYTES")]
			Bytes = 12,
			[OriginalName("TYPE_UINT32")]
			Uint32 = 13,
			[OriginalName("TYPE_ENUM")]
			Enum = 14,
			[OriginalName("TYPE_SFIXED32")]
			Sfixed32 = 15,
			[OriginalName("TYPE_SFIXED64")]
			Sfixed64 = 16,
			[OriginalName("TYPE_SINT32")]
			Sint32 = 17,
			[OriginalName("TYPE_SINT64")]
			Sint64 = 18
		}

		public enum Label
		{
			[OriginalName("LABEL_OPTIONAL")]
			Optional = 1,
			[OriginalName("LABEL_REPEATED")]
			Repeated = 3,
			[OriginalName("LABEL_REQUIRED")]
			Required = 2
		}
	}

	private static readonly MessageParser<FieldDescriptorProto> _parser;

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	private static readonly string NameDefaultValue;

	private string name_;

	private static readonly int NumberDefaultValue;

	private int number_;

	private static readonly Types.Label LabelDefaultValue;

	private Types.Label label_;

	private static readonly Types.Type TypeDefaultValue;

	private Types.Type type_;

	private static readonly string TypeNameDefaultValue;

	private string typeName_;

	private static readonly string ExtendeeDefaultValue;

	private string extendee_;

	private static readonly string DefaultValueDefaultValue;

	private string defaultValue_;

	private static readonly int OneofIndexDefaultValue;

	private int oneofIndex_;

	private static readonly string JsonNameDefaultValue;

	private string jsonName_;

	private FieldOptions options_;

	private static readonly bool Proto3OptionalDefaultValue;

	private bool proto3Optional_;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FieldDescriptorProto> Parser => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string Name
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool HasName => false;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int Number
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumber => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Label Label
	{
		get
		{
			return (Types.Label)0;
		}
		set
		{
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool HasLabel => false;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public Types.Type Type
	{
		get
		{
			return (Types.Type)0;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasType => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string TypeName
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
	public bool HasTypeName => false;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string Extendee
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
	public bool HasExtendee => false;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string DefaultValue
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool HasDefaultValue => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OneofIndex
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool HasOneofIndex => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string JsonName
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
	public bool HasJsonName => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FieldOptions Options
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
	public bool Proto3Optional
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasProto3Optional => false;

	private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
	{
		return null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FieldDescriptorProto()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FieldDescriptorProto(FieldDescriptorProto other)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FieldDescriptorProto Clone()
	{
		return null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearName()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumber()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLabel()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearType()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void ClearTypeName()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearExtendee()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDefaultValue()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOneofIndex()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearJsonName()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearProto3Optional()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FieldDescriptorProto other)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		return 0;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FieldDescriptorProto other)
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
}
