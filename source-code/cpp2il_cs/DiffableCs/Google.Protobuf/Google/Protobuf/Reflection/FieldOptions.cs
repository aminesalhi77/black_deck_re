namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class FieldOptions : IExtendableMessage<FieldOptions>, IMessage<FieldOptions>, IMessage, IEquatable<FieldOptions>, IDeepCloneable<FieldOptions>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal FieldOptions <.cctor>b__140_0() { }

		internal int <.cctor>b__140_1(OptionTargetType x) { }

		internal OptionTargetType <.cctor>b__140_2(int x) { }

	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	internal static class Types
	{
		internal enum CType
		{
			String = 0,
			Cord = 1,
			StringPiece = 2,
		}

		[DebuggerDisplay("{ToString(),nq}")]
		internal sealed class EditionDefault : IMessage<EditionDefault>, IMessage, IEquatable<EditionDefault>, IDeepCloneable<EditionDefault>, IBufferMessage
		{
			[CompilerGenerated]
			private sealed class <>c
			{
				public static readonly <>c <>9; //Field offset: 0x0

				private static <>c() { }

				public <>c() { }

				internal EditionDefault <.cctor>b__41_0() { }

			}

			private static readonly MessageParser<EditionDefault> _parser; //Field offset: 0x0
			private static readonly Edition EditionDefaultValue; //Field offset: 0x8
			private static readonly string ValueDefaultValue; //Field offset: 0x10
			private UnknownFieldSet _unknownFields; //Field offset: 0x10
			private int _hasBits0; //Field offset: 0x18
			private Edition edition_; //Field offset: 0x1C
			private string value_; //Field offset: 0x20

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor
			{
				 get { } //Length: 208
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Edition Edition
			{
				 get { } //Length: 112
				 set { } //Length: 16
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasEdition
			{
				 get { } //Length: 12
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasValue
			{
				 get { } //Length: 16
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<EditionDefault> Parser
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
			public string Value
			{
				 get { } //Length: 100
				 set { } //Length: 124
			}

			private static EditionDefault() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EditionDefault() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EditionDefault(EditionDefault other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int CalculateSize() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearEdition() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearValue() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override EditionDefault Clone() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(EditionDefault other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual bool Equals(object other) { }

			public static MessageDescriptor get_Descriptor() { }

			public Edition get_Edition() { }

			public bool get_HasEdition() { }

			public bool get_HasValue() { }

			public static MessageParser<EditionDefault> get_Parser() { }

			public string get_Value() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual int GetHashCode() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override void MergeFrom(EditionDefault other) { }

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

			public void set_Edition(Edition value) { }

			public void set_Value(string value) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual string ToString() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override void WriteTo(CodedOutputStream output) { }

		}

		[DebuggerDisplay("{ToString(),nq}")]
		internal sealed class FeatureSupport : IMessage<FeatureSupport>, IMessage, IEquatable<FeatureSupport>, IDeepCloneable<FeatureSupport>, IBufferMessage
		{
			[CompilerGenerated]
			private sealed class <>c
			{
				public static readonly <>c <>9; //Field offset: 0x0

				private static <>c() { }

				public <>c() { }

				internal FeatureSupport <.cctor>b__59_0() { }

			}

			private static readonly MessageParser<FeatureSupport> _parser; //Field offset: 0x0
			private static readonly Edition EditionIntroducedDefaultValue; //Field offset: 0x8
			private static readonly Edition EditionDeprecatedDefaultValue; //Field offset: 0xC
			private static readonly string DeprecationWarningDefaultValue; //Field offset: 0x10
			private static readonly Edition EditionRemovedDefaultValue; //Field offset: 0x18
			private UnknownFieldSet _unknownFields; //Field offset: 0x10
			private int _hasBits0; //Field offset: 0x18
			private Edition editionIntroduced_; //Field offset: 0x1C
			private Edition editionDeprecated_; //Field offset: 0x20
			private string deprecationWarning_; //Field offset: 0x28
			private Edition editionRemoved_; //Field offset: 0x30

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string DeprecationWarning
			{
				 get { } //Length: 100
				 set { } //Length: 124
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor
			{
				 get { } //Length: 208
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Edition EditionDeprecated
			{
				 get { } //Length: 112
				 set { } //Length: 20
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Edition EditionIntroduced
			{
				 get { } //Length: 112
				 set { } //Length: 16
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Edition EditionRemoved
			{
				 get { } //Length: 112
				 set { } //Length: 20
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasDeprecationWarning
			{
				 get { } //Length: 16
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasEditionDeprecated
			{
				 get { } //Length: 12
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasEditionIntroduced
			{
				 get { } //Length: 12
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasEditionRemoved
			{
				 get { } //Length: 12
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<FeatureSupport> Parser
			{
				 get { } //Length: 88
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
			{
				private get { } //Length: 76
			}

			private static FeatureSupport() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FeatureSupport() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FeatureSupport(FeatureSupport other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int CalculateSize() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearDeprecationWarning() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearEditionDeprecated() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearEditionIntroduced() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearEditionRemoved() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override FeatureSupport Clone() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(FeatureSupport other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual bool Equals(object other) { }

			public string get_DeprecationWarning() { }

			public static MessageDescriptor get_Descriptor() { }

			public Edition get_EditionDeprecated() { }

			public Edition get_EditionIntroduced() { }

			public Edition get_EditionRemoved() { }

			public bool get_HasDeprecationWarning() { }

			public bool get_HasEditionDeprecated() { }

			public bool get_HasEditionIntroduced() { }

			public bool get_HasEditionRemoved() { }

			public static MessageParser<FeatureSupport> get_Parser() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual int GetHashCode() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override void MergeFrom(FeatureSupport other) { }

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

			public void set_DeprecationWarning(string value) { }

			public void set_EditionDeprecated(Edition value) { }

			public void set_EditionIntroduced(Edition value) { }

			public void set_EditionRemoved(Edition value) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual string ToString() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override void WriteTo(CodedOutputStream output) { }

		}

		internal enum JSType
		{
			JsNormal = 0,
			JsString = 1,
			JsNumber = 2,
		}

		internal enum OptionRetention
		{
			RetentionUnknown = 0,
			RetentionRuntime = 1,
			RetentionSource = 2,
		}

		internal enum OptionTargetType
		{
			TargetTypeUnknown = 0,
			TargetTypeFile = 1,
			TargetTypeExtensionRange = 2,
			TargetTypeMessage = 3,
			TargetTypeField = 4,
			TargetTypeOneof = 5,
			TargetTypeEnum = 6,
			TargetTypeEnumEntry = 7,
			TargetTypeService = 8,
			TargetTypeMethod = 9,
		}


	}

	private static readonly MessageParser<FieldOptions> _parser; //Field offset: 0x0
	private static readonly CType CtypeDefaultValue; //Field offset: 0x8
	private static readonly bool PackedDefaultValue; //Field offset: 0xC
	private static readonly JSType JstypeDefaultValue; //Field offset: 0x10
	private static readonly bool LazyDefaultValue; //Field offset: 0x14
	private static readonly bool UnverifiedLazyDefaultValue; //Field offset: 0x15
	private static readonly bool DeprecatedDefaultValue; //Field offset: 0x16
	private static readonly bool WeakDefaultValue; //Field offset: 0x17
	private static readonly bool DebugRedactDefaultValue; //Field offset: 0x18
	private static readonly OptionRetention RetentionDefaultValue; //Field offset: 0x1C
	private static readonly FieldCodec<OptionTargetType> _repeated_targets_codec; //Field offset: 0x20
	private static readonly FieldCodec<EditionDefault> _repeated_editionDefaults_codec; //Field offset: 0x28
	private static readonly FieldCodec<UninterpretedOption> _repeated_uninterpretedOption_codec; //Field offset: 0x30
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	internal ExtensionSet<FieldOptions> _extensions; //Field offset: 0x18
	private int _hasBits0; //Field offset: 0x20
	private CType ctype_; //Field offset: 0x24
	private bool packed_; //Field offset: 0x28
	private JSType jstype_; //Field offset: 0x2C
	private bool lazy_; //Field offset: 0x30
	private bool unverifiedLazy_; //Field offset: 0x31
	private bool deprecated_; //Field offset: 0x32
	private bool weak_; //Field offset: 0x33
	private bool debugRedact_; //Field offset: 0x34
	private OptionRetention retention_; //Field offset: 0x38
	private readonly RepeatedField<OptionTargetType> targets_; //Field offset: 0x40
	private readonly RepeatedField<EditionDefault> editionDefaults_; //Field offset: 0x48
	private FeatureSet features_; //Field offset: 0x50
	private FeatureSupport featureSupport_; //Field offset: 0x58
	private readonly RepeatedField<UninterpretedOption> uninterpretedOption_; //Field offset: 0x60

	private ExtensionSet<FieldOptions> _Extensions
	{
		private get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CType Ctype
	{
		 get { } //Length: 112
		 set { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DebugRedact
	{
		 get { } //Length: 112
		 set { } //Length: 24
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Deprecated
	{
		 get { } //Length: 112
		 set { } //Length: 24
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EditionDefault> EditionDefaults
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FeatureSet Features
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FeatureSupport FeatureSupport
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCtype
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDebugRedact
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecated
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasJstype
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLazy
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPacked
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRetention
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUnverifiedLazy
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasWeak
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JSType Jstype
	{
		 get { } //Length: 112
		 set { } //Length: 20
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Lazy
	{
		 get { } //Length: 112
		 set { } //Length: 24
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Packed
	{
		 get { } //Length: 112
		 set { } //Length: 24
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FieldOptions> Parser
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
	public OptionRetention Retention
	{
		 get { } //Length: 112
		 set { } //Length: 20
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OptionTargetType> Targets
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<UninterpretedOption> UninterpretedOption
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UnverifiedLazy
	{
		 get { } //Length: 112
		 set { } //Length: 24
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Weak
	{
		 get { } //Length: 112
		 set { } //Length: 24
	}

	private static FieldOptions() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FieldOptions() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FieldOptions(FieldOptions other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCtype() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDebugRedact() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecated() { }

	public override void ClearExtension(Extension<FieldOptions, TValue> extension) { }

	public override void ClearExtension(RepeatedExtension<FieldOptions, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearJstype() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLazy() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPacked() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRetention() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUnverifiedLazy() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearWeak() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override FieldOptions Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(FieldOptions other) { }

	private ExtensionSet<FieldOptions> get__Extensions() { }

	public CType get_Ctype() { }

	public bool get_DebugRedact() { }

	public bool get_Deprecated() { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<EditionDefault> get_EditionDefaults() { }

	public FeatureSet get_Features() { }

	public FeatureSupport get_FeatureSupport() { }

	public bool get_HasCtype() { }

	public bool get_HasDebugRedact() { }

	public bool get_HasDeprecated() { }

	public bool get_HasJstype() { }

	public bool get_HasLazy() { }

	public bool get_HasPacked() { }

	public bool get_HasRetention() { }

	public bool get_HasUnverifiedLazy() { }

	public bool get_HasWeak() { }

	public JSType get_Jstype() { }

	public bool get_Lazy() { }

	public bool get_Packed() { }

	public static MessageParser<FieldOptions> get_Parser() { }

	public OptionRetention get_Retention() { }

	public RepeatedField<OptionTargetType> get_Targets() { }

	public RepeatedField<UninterpretedOption> get_UninterpretedOption() { }

	public bool get_UnverifiedLazy() { }

	public bool get_Weak() { }

	public override RepeatedField<TValue> GetExtension(RepeatedExtension<FieldOptions, TValue> extension) { }

	public override TValue GetExtension(Extension<FieldOptions, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	public override RepeatedField<TValue> GetOrInitializeExtension(RepeatedExtension<FieldOptions, TValue> extension) { }

	public override bool HasExtension(Extension<FieldOptions, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(FieldOptions other) { }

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

	public void set_Ctype(CType value) { }

	public void set_DebugRedact(bool value) { }

	public void set_Deprecated(bool value) { }

	public void set_Features(FeatureSet value) { }

	public void set_FeatureSupport(FeatureSupport value) { }

	public void set_Jstype(JSType value) { }

	public void set_Lazy(bool value) { }

	public void set_Packed(bool value) { }

	public void set_Retention(OptionRetention value) { }

	public void set_UnverifiedLazy(bool value) { }

	public void set_Weak(bool value) { }

	public override void SetExtension(Extension<FieldOptions, TValue> extension, TValue value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

