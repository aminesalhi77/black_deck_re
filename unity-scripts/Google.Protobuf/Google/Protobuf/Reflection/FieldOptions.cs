using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class FieldOptions : IExtendableMessage<FieldOptions>, IMessage<FieldOptions>, IMessage, IEquatable<FieldOptions>, IDeepCloneable<FieldOptions>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class Types
	{
		public enum CType
		{
			[OriginalName("STRING")]
			String = 0,
			[OriginalName("CORD")]
			Cord = 1,
			[OriginalName("STRING_PIECE")]
			StringPiece = 2
		}

		public enum JSType
		{
			[OriginalName("JS_NORMAL")]
			JsNormal = 0,
			[OriginalName("JS_STRING")]
			JsString = 1,
			[OriginalName("JS_NUMBER")]
			JsNumber = 2
		}

		public enum OptionRetention
		{
			[OriginalName("RETENTION_UNKNOWN")]
			RetentionUnknown = 0,
			[OriginalName("RETENTION_RUNTIME")]
			RetentionRuntime = 1,
			[OriginalName("RETENTION_SOURCE")]
			RetentionSource = 2
		}

		public enum OptionTargetType
		{
			[OriginalName("TARGET_TYPE_UNKNOWN")]
			TargetTypeUnknown = 0,
			[OriginalName("TARGET_TYPE_FILE")]
			TargetTypeFile = 1,
			[OriginalName("TARGET_TYPE_EXTENSION_RANGE")]
			TargetTypeExtensionRange = 2,
			[OriginalName("TARGET_TYPE_MESSAGE")]
			TargetTypeMessage = 3,
			[OriginalName("TARGET_TYPE_FIELD")]
			TargetTypeField = 4,
			[OriginalName("TARGET_TYPE_ONEOF")]
			TargetTypeOneof = 5,
			[OriginalName("TARGET_TYPE_ENUM")]
			TargetTypeEnum = 6,
			[OriginalName("TARGET_TYPE_ENUM_ENTRY")]
			TargetTypeEnumEntry = 7,
			[OriginalName("TARGET_TYPE_SERVICE")]
			TargetTypeService = 8,
			[OriginalName("TARGET_TYPE_METHOD")]
			TargetTypeMethod = 9
		}

		[DebuggerDisplay("{ToString(),nq}")]
		public sealed class EditionDefault : IMessage<EditionDefault>, IMessage, IEquatable<EditionDefault>, IDeepCloneable<EditionDefault>, IBufferMessage
		{
			private static readonly MessageParser<EditionDefault> _parser;

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			private static readonly Edition EditionDefaultValue;

			private Edition edition_;

			private static readonly string ValueDefaultValue;

			private string value_;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<EditionDefault> Parser => null;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor Descriptor => null;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Edition Edition
			{
				get
				{
					return Edition.Unknown;
				}
				set
				{
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasEdition => false;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string Value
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
			public bool HasValue => false;

			private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
			{
				return null;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EditionDefault()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EditionDefault(EditionDefault other)
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EditionDefault Clone()
			{
				return null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearEdition()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearValue()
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
			public bool Equals(EditionDefault other)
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(EditionDefault other)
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

		[DebuggerDisplay("{ToString(),nq}")]
		public sealed class FeatureSupport : IMessage<FeatureSupport>, IMessage, IEquatable<FeatureSupport>, IDeepCloneable<FeatureSupport>, IBufferMessage
		{
			private static readonly MessageParser<FeatureSupport> _parser;

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			private static readonly Edition EditionIntroducedDefaultValue;

			private Edition editionIntroduced_;

			private static readonly Edition EditionDeprecatedDefaultValue;

			private Edition editionDeprecated_;

			private static readonly string DeprecationWarningDefaultValue;

			private string deprecationWarning_;

			private static readonly Edition EditionRemovedDefaultValue;

			private Edition editionRemoved_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<FeatureSupport> Parser => null;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor Descriptor => null;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public Edition EditionIntroduced
			{
				get
				{
					return Edition.Unknown;
				}
				set
				{
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool HasEditionIntroduced => false;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Edition EditionDeprecated
			{
				get
				{
					return Edition.Unknown;
				}
				set
				{
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasEditionDeprecated => false;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string DeprecationWarning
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
			public bool HasDeprecationWarning => false;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Edition EditionRemoved
			{
				get
				{
					return Edition.Unknown;
				}
				set
				{
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasEditionRemoved => false;

			private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
			{
				return null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FeatureSupport()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FeatureSupport(FeatureSupport other)
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FeatureSupport Clone()
			{
				return null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearEditionIntroduced()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearEditionDeprecated()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void ClearDeprecationWarning()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearEditionRemoved()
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
			public bool Equals(FeatureSupport other)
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(FeatureSupport other)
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
	}

	private static readonly MessageParser<FieldOptions> _parser;

	private UnknownFieldSet _unknownFields;

	internal ExtensionSet<FieldOptions> _extensions;

	private int _hasBits0;

	private static readonly Types.CType CtypeDefaultValue;

	private Types.CType ctype_;

	private static readonly bool PackedDefaultValue;

	private bool packed_;

	private static readonly Types.JSType JstypeDefaultValue;

	private Types.JSType jstype_;

	private static readonly bool LazyDefaultValue;

	private bool lazy_;

	private static readonly bool UnverifiedLazyDefaultValue;

	private bool unverifiedLazy_;

	private static readonly bool DeprecatedDefaultValue;

	private bool deprecated_;

	private static readonly bool WeakDefaultValue;

	private bool weak_;

	private static readonly bool DebugRedactDefaultValue;

	private bool debugRedact_;

	private static readonly Types.OptionRetention RetentionDefaultValue;

	private Types.OptionRetention retention_;

	private static readonly FieldCodec<Types.OptionTargetType> _repeated_targets_codec;

	private readonly RepeatedField<Types.OptionTargetType> targets_;

	private static readonly FieldCodec<Types.EditionDefault> _repeated_editionDefaults_codec;

	private readonly RepeatedField<Types.EditionDefault> editionDefaults_;

	private FeatureSet features_;

	private Types.FeatureSupport featureSupport_;

	private static readonly FieldCodec<UninterpretedOption> _repeated_uninterpretedOption_codec;

	private readonly RepeatedField<UninterpretedOption> uninterpretedOption_;

	private ExtensionSet<FieldOptions> _Extensions => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FieldOptions> Parser => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.CType Ctype
	{
		get
		{
			return Types.CType.String;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCtype => false;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Packed
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool HasPacked => false;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public Types.JSType Jstype
	{
		get
		{
			return Types.JSType.JsNormal;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasJstype => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Lazy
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
	public bool HasLazy => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UnverifiedLazy
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool HasUnverifiedLazy => false;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Deprecated
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool HasDeprecated => false;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Weak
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
	public bool HasWeak => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DebugRedact
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool HasDebugRedact => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.OptionRetention Retention
	{
		get
		{
			return Types.OptionRetention.RetentionUnknown;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRetention => false;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<Types.OptionTargetType> Targets => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Types.EditionDefault> EditionDefaults => null;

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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public Types.FeatureSupport FeatureSupport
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
	public RepeatedField<UninterpretedOption> UninterpretedOption => null;

	private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
	{
		return null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FieldOptions()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FieldOptions(FieldOptions other)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FieldOptions Clone()
	{
		return null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCtype()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPacked()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearJstype()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLazy()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUnverifiedLazy()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecated()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearWeak()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDebugRedact()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRetention()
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
	public bool Equals(FieldOptions other)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public void MergeFrom(FieldOptions other)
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

	public TValue GetExtension<TValue>(Extension<FieldOptions, TValue> extension)
	{
		return default;
	}

	public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<FieldOptions, TValue> extension)
	{
		return null;
	}

	public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<FieldOptions, TValue> extension)
	{
		return null;
	}

	public void SetExtension<TValue>(Extension<FieldOptions, TValue> extension, TValue value)
	{
	}

	public bool HasExtension<TValue>(Extension<FieldOptions, TValue> extension)
	{
		return false;
	}

	public void ClearExtension<TValue>(Extension<FieldOptions, TValue> extension)
	{
	}

	public void ClearExtension<TValue>(RepeatedExtension<FieldOptions, TValue> extension)
	{
	}
}
