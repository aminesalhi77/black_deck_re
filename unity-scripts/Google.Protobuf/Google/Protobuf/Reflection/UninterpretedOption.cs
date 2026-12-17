using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class UninterpretedOption : IMessage<UninterpretedOption>, IMessage, IEquatable<UninterpretedOption>, IDeepCloneable<UninterpretedOption>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		[DebuggerDisplay("{ToString(),nq}")]
		public sealed class NamePart : IMessage<NamePart>, IMessage, IEquatable<NamePart>, IDeepCloneable<NamePart>, IBufferMessage
		{
			private static readonly MessageParser<NamePart> _parser;

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			private static readonly string NamePart_DefaultValue;

			private string namePart_;

			private static readonly bool IsExtensionDefaultValue;

			private bool isExtension_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<NamePart> Parser => null;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => null;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public string NamePart_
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
			public bool HasNamePart_ => false;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool IsExtension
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
			public bool HasIsExtension => false;

			private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
			{
				return null;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NamePart()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NamePart(NamePart other)
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NamePart Clone()
			{
				return null;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void ClearNamePart_()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void ClearIsExtension()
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
			public bool Equals(NamePart other)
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
			public void MergeFrom(NamePart other)
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream input)
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalMergeFrom(ref ParseContext input)
			{
			}
		}
	}

	private static readonly MessageParser<UninterpretedOption> _parser;

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	private static readonly FieldCodec<Types.NamePart> _repeated_name_codec;

	private readonly RepeatedField<Types.NamePart> name_;

	private static readonly string IdentifierValueDefaultValue;

	private string identifierValue_;

	private static readonly ulong PositiveIntValueDefaultValue;

	private ulong positiveIntValue_;

	private static readonly long NegativeIntValueDefaultValue;

	private long negativeIntValue_;

	private static readonly double DoubleValueDefaultValue;

	private double doubleValue_;

	private static readonly ByteString StringValueDefaultValue;

	private ByteString stringValue_;

	private static readonly string AggregateValueDefaultValue;

	private string aggregateValue_;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<UninterpretedOption> Parser => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Types.NamePart> Name => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string IdentifierValue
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
	public bool HasIdentifierValue => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong PositiveIntValue
	{
		get
		{
			return 0uL;
		}
		set
		{
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool HasPositiveIntValue => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NegativeIntValue
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNegativeIntValue => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double DoubleValue
	{
		get
		{
			return 0.0;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDoubleValue => false;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ByteString StringValue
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
	public bool HasStringValue => false;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string AggregateValue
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
	public bool HasAggregateValue => false;

	private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
	{
		return null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UninterpretedOption()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UninterpretedOption(UninterpretedOption other)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UninterpretedOption Clone()
	{
		return null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void ClearIdentifierValue()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPositiveIntValue()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNegativeIntValue()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDoubleValue()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void ClearStringValue()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void ClearAggregateValue()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return false;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(UninterpretedOption other)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public void MergeFrom(UninterpretedOption other)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
	}
}
