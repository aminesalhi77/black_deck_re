namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class FeatureSet : IExtendableMessage<FeatureSet>, IMessage<FeatureSet>, IMessage, IEquatable<FeatureSet>, IDeepCloneable<FeatureSet>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal FeatureSet <.cctor>b__106_0() { }

	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	internal static class Types
	{
		internal enum EnforceNamingStyle
		{
			Unknown = 0,
			Style2024 = 1,
			StyleLegacy = 2,
		}

		internal enum EnumType
		{
			Unknown = 0,
			Open = 1,
			Closed = 2,
		}

		internal enum FieldPresence
		{
			Unknown = 0,
			Explicit = 1,
			Implicit = 2,
			LegacyRequired = 3,
		}

		internal enum JsonFormat
		{
			Unknown = 0,
			Allow = 1,
			LegacyBestEffort = 2,
		}

		internal enum MessageEncoding
		{
			Unknown = 0,
			LengthPrefixed = 1,
			Delimited = 2,
		}

		internal enum RepeatedFieldEncoding
		{
			Unknown = 0,
			Packed = 1,
			Expanded = 2,
		}

		internal enum Utf8Validation
		{
			Unknown = 0,
			Verify = 2,
			None = 3,
		}

		[DebuggerDisplay("{ToString(),nq}")]
		internal sealed class VisibilityFeature : IMessage<VisibilityFeature>, IMessage, IEquatable<VisibilityFeature>, IDeepCloneable<VisibilityFeature>, IBufferMessage
		{
			[CompilerGenerated]
			private sealed class <>c
			{
				public static readonly <>c <>9; //Field offset: 0x0

				private static <>c() { }

				public <>c() { }

				internal VisibilityFeature <.cctor>b__23_0() { }

			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			internal static class Types
			{
				internal enum DefaultSymbolVisibility
				{
					Unknown = 0,
					ExportAll = 1,
					ExportTopLevel = 2,
					LocalAll = 3,
					Strict = 4,
				}


			}

			private static readonly MessageParser<VisibilityFeature> _parser; //Field offset: 0x0
			private UnknownFieldSet _unknownFields; //Field offset: 0x10

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor
			{
				 get { } //Length: 204
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<VisibilityFeature> Parser
			{
				 get { } //Length: 88
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
			{
				private get { } //Length: 76
			}

			private static VisibilityFeature() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public VisibilityFeature() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public VisibilityFeature(VisibilityFeature other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int CalculateSize() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override VisibilityFeature Clone() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual bool Equals(object other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(VisibilityFeature other) { }

			public static MessageDescriptor get_Descriptor() { }

			public static MessageParser<VisibilityFeature> get_Parser() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual int GetHashCode() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override void MergeFrom(VisibilityFeature other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override void MergeFrom(CodedInputStream input) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

			private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual string ToString() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override void WriteTo(CodedOutputStream output) { }

		}


	}

	private static readonly MessageParser<FeatureSet> _parser; //Field offset: 0x0
	private static readonly FieldPresence FieldPresenceDefaultValue; //Field offset: 0x8
	private static readonly EnumType EnumTypeDefaultValue; //Field offset: 0xC
	private static readonly RepeatedFieldEncoding RepeatedFieldEncodingDefaultValue; //Field offset: 0x10
	private static readonly Utf8Validation Utf8ValidationDefaultValue; //Field offset: 0x14
	private static readonly MessageEncoding MessageEncodingDefaultValue; //Field offset: 0x18
	private static readonly JsonFormat JsonFormatDefaultValue; //Field offset: 0x1C
	private static readonly EnforceNamingStyle EnforceNamingStyleDefaultValue; //Field offset: 0x20
	private static readonly DefaultSymbolVisibility DefaultSymbolVisibilityDefaultValue; //Field offset: 0x24
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	internal ExtensionSet<FeatureSet> _extensions; //Field offset: 0x18
	private int _hasBits0; //Field offset: 0x20
	private FieldPresence fieldPresence_; //Field offset: 0x24
	private EnumType enumType_; //Field offset: 0x28
	private RepeatedFieldEncoding repeatedFieldEncoding_; //Field offset: 0x2C
	private Utf8Validation utf8Validation_; //Field offset: 0x30
	private MessageEncoding messageEncoding_; //Field offset: 0x34
	private JsonFormat jsonFormat_; //Field offset: 0x38
	private EnforceNamingStyle enforceNamingStyle_; //Field offset: 0x3C
	private DefaultSymbolVisibility defaultSymbolVisibility_; //Field offset: 0x40

	private ExtensionSet<FeatureSet> _Extensions
	{
		private get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DefaultSymbolVisibility DefaultSymbolVisibility
	{
		 get { } //Length: 112
		 set { } //Length: 20
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnforceNamingStyle EnforceNamingStyle
	{
		 get { } //Length: 112
		 set { } //Length: 20
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnumType EnumType
	{
		 get { } //Length: 112
		 set { } //Length: 20
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FieldPresence FieldPresence
	{
		 get { } //Length: 112
		 set { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDefaultSymbolVisibility
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEnforceNamingStyle
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEnumType
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFieldPresence
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasJsonFormat
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMessageEncoding
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRepeatedFieldEncoding
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUtf8Validation
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JsonFormat JsonFormat
	{
		 get { } //Length: 112
		 set { } //Length: 20
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MessageEncoding MessageEncoding
	{
		 get { } //Length: 112
		 set { } //Length: 20
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FeatureSet> Parser
	{
		 get { } //Length: 88
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 76
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedFieldEncoding RepeatedFieldEncoding
	{
		 get { } //Length: 112
		 set { } //Length: 20
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Utf8Validation Utf8Validation
	{
		 get { } //Length: 112
		 set { } //Length: 20
	}

	private static FeatureSet() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FeatureSet(FeatureSet other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FeatureSet() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDefaultSymbolVisibility() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEnforceNamingStyle() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEnumType() { }

	public override void ClearExtension(Extension<FeatureSet, TValue> extension) { }

	public override void ClearExtension(RepeatedExtension<FeatureSet, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFieldPresence() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearJsonFormat() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMessageEncoding() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRepeatedFieldEncoding() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUtf8Validation() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override FeatureSet Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(FeatureSet other) { }

	private ExtensionSet<FeatureSet> get__Extensions() { }

	public DefaultSymbolVisibility get_DefaultSymbolVisibility() { }

	public static MessageDescriptor get_Descriptor() { }

	public EnforceNamingStyle get_EnforceNamingStyle() { }

	public EnumType get_EnumType() { }

	public FieldPresence get_FieldPresence() { }

	public bool get_HasDefaultSymbolVisibility() { }

	public bool get_HasEnforceNamingStyle() { }

	public bool get_HasEnumType() { }

	public bool get_HasFieldPresence() { }

	public bool get_HasJsonFormat() { }

	public bool get_HasMessageEncoding() { }

	public bool get_HasRepeatedFieldEncoding() { }

	public bool get_HasUtf8Validation() { }

	public JsonFormat get_JsonFormat() { }

	public MessageEncoding get_MessageEncoding() { }

	public static MessageParser<FeatureSet> get_Parser() { }

	public RepeatedFieldEncoding get_RepeatedFieldEncoding() { }

	public Utf8Validation get_Utf8Validation() { }

	public override RepeatedField<TValue> GetExtension(RepeatedExtension<FeatureSet, TValue> extension) { }

	public override TValue GetExtension(Extension<FeatureSet, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	public override RepeatedField<TValue> GetOrInitializeExtension(RepeatedExtension<FeatureSet, TValue> extension) { }

	public override bool HasExtension(Extension<FeatureSet, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(FeatureSet other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_DefaultSymbolVisibility(DefaultSymbolVisibility value) { }

	public void set_EnforceNamingStyle(EnforceNamingStyle value) { }

	public void set_EnumType(EnumType value) { }

	public void set_FieldPresence(FieldPresence value) { }

	public void set_JsonFormat(JsonFormat value) { }

	public void set_MessageEncoding(MessageEncoding value) { }

	public void set_RepeatedFieldEncoding(RepeatedFieldEncoding value) { }

	public void set_Utf8Validation(Utf8Validation value) { }

	public override void SetExtension(Extension<FeatureSet, TValue> extension, TValue value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

