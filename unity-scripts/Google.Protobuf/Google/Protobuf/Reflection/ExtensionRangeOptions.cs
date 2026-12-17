using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ExtensionRangeOptions : IExtendableMessage<ExtensionRangeOptions>, IMessage<ExtensionRangeOptions>, IMessage, IEquatable<ExtensionRangeOptions>, IDeepCloneable<ExtensionRangeOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum VerificationState
		{
			[OriginalName("DECLARATION")]
			Declaration = 0,
			[OriginalName("UNVERIFIED")]
			Unverified = 1
		}

		[DebuggerDisplay("{ToString(),nq}")]
		public sealed class Declaration : IMessage<Declaration>, IMessage, IEquatable<Declaration>, IDeepCloneable<Declaration>, IBufferMessage
		{
			private static readonly MessageParser<Declaration> _parser;

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			private static readonly int NumberDefaultValue;

			private int number_;

			private static readonly string FullNameDefaultValue;

			private string fullName_;

			private static readonly string TypeDefaultValue;

			private string type_;

			private static readonly bool ReservedDefaultValue;

			private bool reserved_;

			private static readonly bool RepeatedDefaultValue;

			private bool repeated_;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<Declaration> Parser => null;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor Descriptor => null;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool HasNumber => false;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public string FullName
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
			public bool HasFullName => false;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string Type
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
			public bool HasType => false;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Reserved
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
			public bool HasReserved => false;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Repeated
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
			public bool HasRepeated => false;

			private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
			{
				return null;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public Declaration()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Declaration(Declaration other)
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Declaration Clone()
			{
				return null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearNumber()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearFullName()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearType()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearReserved()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearRepeated()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return false;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(Declaration other)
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
			public void MergeFrom(Declaration other)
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
		}
	}

	private static readonly MessageParser<ExtensionRangeOptions> _parser;

	private UnknownFieldSet _unknownFields;

	internal ExtensionSet<ExtensionRangeOptions> _extensions;

	private int _hasBits0;

	private static readonly FieldCodec<UninterpretedOption> _repeated_uninterpretedOption_codec;

	private readonly RepeatedField<UninterpretedOption> uninterpretedOption_;

	private static readonly FieldCodec<Types.Declaration> _repeated_declaration_codec;

	private readonly RepeatedField<Types.Declaration> declaration_;

	private FeatureSet features_;

	private static readonly Types.VerificationState VerificationDefaultValue;

	private Types.VerificationState verification_;

	private ExtensionSet<ExtensionRangeOptions> _Extensions => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ExtensionRangeOptions> Parser => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<UninterpretedOption> UninterpretedOption => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<Types.Declaration> Declaration => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FeatureSet Features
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
	public Types.VerificationState Verification
	{
		get
		{
			return Types.VerificationState.Declaration;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasVerification => false;

	private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
	{
		return null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExtensionRangeOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExtensionRangeOptions(ExtensionRangeOptions other)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExtensionRangeOptions Clone()
	{
		return null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVerification()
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
	public bool Equals(ExtensionRangeOptions other)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ExtensionRangeOptions other)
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

	public TValue GetExtension<TValue>(Extension<ExtensionRangeOptions, TValue> extension)
	{
		return default;
	}

	public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<ExtensionRangeOptions, TValue> extension)
	{
		return null;
	}

	public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<ExtensionRangeOptions, TValue> extension)
	{
		return null;
	}

	public void SetExtension<TValue>(Extension<ExtensionRangeOptions, TValue> extension, TValue value)
	{
	}

	public bool HasExtension<TValue>(Extension<ExtensionRangeOptions, TValue> extension)
	{
		return false;
	}

	public void ClearExtension<TValue>(Extension<ExtensionRangeOptions, TValue> extension)
	{
	}

	public void ClearExtension<TValue>(RepeatedExtension<ExtensionRangeOptions, TValue> extension)
	{
	}
}
