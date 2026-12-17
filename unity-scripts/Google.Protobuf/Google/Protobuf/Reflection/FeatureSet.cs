using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class FeatureSet : IExtendableMessage<FeatureSet>, IMessage<FeatureSet>, IMessage, IEquatable<FeatureSet>, IDeepCloneable<FeatureSet>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum FieldPresence
		{
			[OriginalName("FIELD_PRESENCE_UNKNOWN")]
			Unknown = 0,
			[OriginalName("EXPLICIT")]
			Explicit = 1,
			[OriginalName("IMPLICIT")]
			Implicit = 2,
			[OriginalName("LEGACY_REQUIRED")]
			LegacyRequired = 3
		}

		public enum EnumType
		{
			[OriginalName("ENUM_TYPE_UNKNOWN")]
			Unknown = 0,
			[OriginalName("OPEN")]
			Open = 1,
			[OriginalName("CLOSED")]
			Closed = 2
		}

		public enum RepeatedFieldEncoding
		{
			[OriginalName("REPEATED_FIELD_ENCODING_UNKNOWN")]
			Unknown = 0,
			[OriginalName("PACKED")]
			Packed = 1,
			[OriginalName("EXPANDED")]
			Expanded = 2
		}

		public enum Utf8Validation
		{
			[OriginalName("UTF8_VALIDATION_UNKNOWN")]
			Unknown = 0,
			[OriginalName("VERIFY")]
			Verify = 2,
			[OriginalName("NONE")]
			None = 3
		}

		public enum MessageEncoding
		{
			[OriginalName("MESSAGE_ENCODING_UNKNOWN")]
			Unknown = 0,
			[OriginalName("LENGTH_PREFIXED")]
			LengthPrefixed = 1,
			[OriginalName("DELIMITED")]
			Delimited = 2
		}

		public enum JsonFormat
		{
			[OriginalName("JSON_FORMAT_UNKNOWN")]
			Unknown = 0,
			[OriginalName("ALLOW")]
			Allow = 1,
			[OriginalName("LEGACY_BEST_EFFORT")]
			LegacyBestEffort = 2
		}

		public enum EnforceNamingStyle
		{
			[OriginalName("ENFORCE_NAMING_STYLE_UNKNOWN")]
			Unknown = 0,
			[OriginalName("STYLE2024")]
			Style2024 = 1,
			[OriginalName("STYLE_LEGACY")]
			StyleLegacy = 2
		}

		[DebuggerDisplay("{ToString(),nq}")]
		public sealed class VisibilityFeature : IMessage<VisibilityFeature>, IMessage, IEquatable<VisibilityFeature>, IDeepCloneable<VisibilityFeature>, IBufferMessage
		{
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static class Types
			{
				public enum DefaultSymbolVisibility
				{
					[OriginalName("DEFAULT_SYMBOL_VISIBILITY_UNKNOWN")]
					Unknown = 0,
					[OriginalName("EXPORT_ALL")]
					ExportAll = 1,
					[OriginalName("EXPORT_TOP_LEVEL")]
					ExportTopLevel = 2,
					[OriginalName("LOCAL_ALL")]
					LocalAll = 3,
					[OriginalName("STRICT")]
					Strict = 4
				}
			}

			private static readonly MessageParser<VisibilityFeature> _parser;

			private UnknownFieldSet _unknownFields;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<VisibilityFeature> Parser => null;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => null;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

			private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
			{
				return null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public VisibilityFeature()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public VisibilityFeature(VisibilityFeature other)
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public VisibilityFeature Clone()
			{
				return null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return false;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(VisibilityFeature other)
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
			public void MergeFrom(VisibilityFeature other)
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

	private static readonly MessageParser<FeatureSet> _parser;

	private UnknownFieldSet _unknownFields;

	internal ExtensionSet<FeatureSet> _extensions;

	private int _hasBits0;

	private static readonly Types.FieldPresence FieldPresenceDefaultValue;

	private Types.FieldPresence fieldPresence_;

	private static readonly Types.EnumType EnumTypeDefaultValue;

	private Types.EnumType enumType_;

	private static readonly Types.RepeatedFieldEncoding RepeatedFieldEncodingDefaultValue;

	private Types.RepeatedFieldEncoding repeatedFieldEncoding_;

	private static readonly Types.Utf8Validation Utf8ValidationDefaultValue;

	private Types.Utf8Validation utf8Validation_;

	private static readonly Types.MessageEncoding MessageEncodingDefaultValue;

	private Types.MessageEncoding messageEncoding_;

	private static readonly Types.JsonFormat JsonFormatDefaultValue;

	private Types.JsonFormat jsonFormat_;

	private static readonly Types.EnforceNamingStyle EnforceNamingStyleDefaultValue;

	private Types.EnforceNamingStyle enforceNamingStyle_;

	private static readonly Types.VisibilityFeature.Types.DefaultSymbolVisibility DefaultSymbolVisibilityDefaultValue;

	private Types.VisibilityFeature.Types.DefaultSymbolVisibility defaultSymbolVisibility_;

	private ExtensionSet<FeatureSet> _Extensions => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FeatureSet> Parser => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.FieldPresence FieldPresence
	{
		get
		{
			return Types.FieldPresence.Unknown;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFieldPresence => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.EnumType EnumType
	{
		get
		{
			return Types.EnumType.Unknown;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEnumType => false;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public Types.RepeatedFieldEncoding RepeatedFieldEncoding
	{
		get
		{
			return Types.RepeatedFieldEncoding.Unknown;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRepeatedFieldEncoding => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Utf8Validation Utf8Validation
	{
		get
		{
			return Types.Utf8Validation.Unknown;
		}
		set
		{
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool HasUtf8Validation => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.MessageEncoding MessageEncoding
	{
		get
		{
			return Types.MessageEncoding.Unknown;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMessageEncoding => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.JsonFormat JsonFormat
	{
		get
		{
			return Types.JsonFormat.Unknown;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasJsonFormat => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.EnforceNamingStyle EnforceNamingStyle
	{
		get
		{
			return Types.EnforceNamingStyle.Unknown;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEnforceNamingStyle => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.VisibilityFeature.Types.DefaultSymbolVisibility DefaultSymbolVisibility
	{
		get
		{
			return Types.VisibilityFeature.Types.DefaultSymbolVisibility.Unknown;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDefaultSymbolVisibility => false;

	private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
	{
		return null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FeatureSet()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FeatureSet(FeatureSet other)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FeatureSet Clone()
	{
		return null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void ClearFieldPresence()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void ClearEnumType()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void ClearRepeatedFieldEncoding()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUtf8Validation()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMessageEncoding()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void ClearJsonFormat()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEnforceNamingStyle()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDefaultSymbolVisibility()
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
	public bool Equals(FeatureSet other)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public void MergeFrom(FeatureSet other)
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

	public TValue GetExtension<TValue>(Extension<FeatureSet, TValue> extension)
	{
		return default;
	}

	public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<FeatureSet, TValue> extension)
	{
		return null;
	}

	public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<FeatureSet, TValue> extension)
	{
		return null;
	}

	public void SetExtension<TValue>(Extension<FeatureSet, TValue> extension, TValue value)
	{
	}

	public bool HasExtension<TValue>(Extension<FeatureSet, TValue> extension)
	{
		return false;
	}

	public void ClearExtension<TValue>(Extension<FeatureSet, TValue> extension)
	{
	}

	public void ClearExtension<TValue>(RepeatedExtension<FeatureSet, TValue> extension)
	{
	}
}
