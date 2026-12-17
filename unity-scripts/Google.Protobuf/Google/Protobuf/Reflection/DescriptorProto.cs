using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class DescriptorProto : IMessage<DescriptorProto>, IMessage, IEquatable<DescriptorProto>, IDeepCloneable<DescriptorProto>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class Types
	{
		[DebuggerDisplay("{ToString(),nq}")]
		public sealed class ExtensionRange : IMessage<ExtensionRange>, IMessage, IEquatable<ExtensionRange>, IDeepCloneable<ExtensionRange>, IBufferMessage
		{
			private static readonly MessageParser<ExtensionRange> _parser;

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			private static readonly int StartDefaultValue;

			private int start_;

			private static readonly int EndDefaultValue;

			private int end_;

			private ExtensionRangeOptions options_;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<ExtensionRange> Parser => null;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => null;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int Start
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
			public bool HasStart => false;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int End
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
			public bool HasEnd => false;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ExtensionRangeOptions Options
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ExtensionRange()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ExtensionRange(ExtensionRange other)
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ExtensionRange Clone()
			{
				return null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearStart()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearEnd()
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
			public bool Equals(ExtensionRange other)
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
			public void MergeFrom(ExtensionRange other)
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

		[DebuggerDisplay("{ToString(),nq}")]
		public sealed class ReservedRange : IMessage<ReservedRange>, IMessage, IEquatable<ReservedRange>, IDeepCloneable<ReservedRange>, IBufferMessage
		{
			private static readonly MessageParser<ReservedRange> _parser;

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			private static readonly int StartDefaultValue;

			private int start_;

			private static readonly int EndDefaultValue;

			private int end_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<ReservedRange> Parser => null;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => null;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int Start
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
			public bool HasStart => false;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int End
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
			public bool HasEnd => false;

			private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
			{
				return null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ReservedRange()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ReservedRange(ReservedRange other)
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ReservedRange Clone()
			{
				return null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearStart()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearEnd()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object other)
			{
				return false;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(ReservedRange other)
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(ReservedRange other)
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
	}

	private static readonly MessageParser<DescriptorProto> _parser;

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	private static readonly string NameDefaultValue;

	private string name_;

	private static readonly FieldCodec<FieldDescriptorProto> _repeated_field_codec;

	private readonly RepeatedField<FieldDescriptorProto> field_;

	private static readonly FieldCodec<FieldDescriptorProto> _repeated_extension_codec;

	private readonly RepeatedField<FieldDescriptorProto> extension_;

	private static readonly FieldCodec<DescriptorProto> _repeated_nestedType_codec;

	private readonly RepeatedField<DescriptorProto> nestedType_;

	private static readonly FieldCodec<EnumDescriptorProto> _repeated_enumType_codec;

	private readonly RepeatedField<EnumDescriptorProto> enumType_;

	private static readonly FieldCodec<Types.ExtensionRange> _repeated_extensionRange_codec;

	private readonly RepeatedField<Types.ExtensionRange> extensionRange_;

	private static readonly FieldCodec<OneofDescriptorProto> _repeated_oneofDecl_codec;

	private readonly RepeatedField<OneofDescriptorProto> oneofDecl_;

	private MessageOptions options_;

	private static readonly FieldCodec<Types.ReservedRange> _repeated_reservedRange_codec;

	private readonly RepeatedField<Types.ReservedRange> reservedRange_;

	private static readonly FieldCodec<string> _repeated_reservedName_codec;

	private readonly RepeatedField<string> reservedName_;

	private static readonly SymbolVisibility VisibilityDefaultValue;

	private SymbolVisibility visibility_;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DescriptorProto> Parser => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasName => false;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<FieldDescriptorProto> Field => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<FieldDescriptorProto> Extension => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<DescriptorProto> NestedType => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EnumDescriptorProto> EnumType => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Types.ExtensionRange> ExtensionRange => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OneofDescriptorProto> OneofDecl => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MessageOptions Options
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
	public RepeatedField<Types.ReservedRange> ReservedRange => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> ReservedName => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SymbolVisibility Visibility
	{
		get
		{
			return SymbolVisibility.VisibilityUnset;
		}
		set
		{
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool HasVisibility => false;

	private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
	{
		return null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DescriptorProto()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DescriptorProto(DescriptorProto other)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DescriptorProto Clone()
	{
		return null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void ClearName()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVisibility()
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
	public bool Equals(DescriptorProto other)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DescriptorProto other)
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
