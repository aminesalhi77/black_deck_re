namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class EnumOptions : IExtendableMessage<EnumOptions>, IMessage<EnumOptions>, IMessage, IEquatable<EnumOptions>, IDeepCloneable<EnumOptions>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal EnumOptions <.cctor>b__70_0() { }

	}

	private static readonly MessageParser<EnumOptions> _parser; //Field offset: 0x0
	private static readonly bool AllowAliasDefaultValue; //Field offset: 0x8
	private static readonly bool DeprecatedDefaultValue; //Field offset: 0x9
	private static readonly bool DeprecatedLegacyJsonFieldConflictsDefaultValue; //Field offset: 0xA
	private static readonly FieldCodec<UninterpretedOption> _repeated_uninterpretedOption_codec; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	internal ExtensionSet<EnumOptions> _extensions; //Field offset: 0x18
	private int _hasBits0; //Field offset: 0x20
	private bool allowAlias_; //Field offset: 0x24
	private bool deprecated_; //Field offset: 0x25
	private bool deprecatedLegacyJsonFieldConflicts_; //Field offset: 0x26
	private FeatureSet features_; //Field offset: 0x28
	private readonly RepeatedField<UninterpretedOption> uninterpretedOption_; //Field offset: 0x30

	private ExtensionSet<EnumOptions> _Extensions
	{
		private get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AllowAlias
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
	[Obsolete]
	public bool DeprecatedLegacyJsonFieldConflicts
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
	public FeatureSet Features
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAllowAlias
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
	[Obsolete]
	public bool HasDeprecatedLegacyJsonFieldConflicts
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EnumOptions> Parser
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
	public RepeatedField<UninterpretedOption> UninterpretedOption
	{
		 get { } //Length: 8
	}

	private static EnumOptions() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnumOptions() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnumOptions(EnumOptions other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAllowAlias() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecated() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public void ClearDeprecatedLegacyJsonFieldConflicts() { }

	public override void ClearExtension(Extension<EnumOptions, TValue> extension) { }

	public override void ClearExtension(RepeatedExtension<EnumOptions, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override EnumOptions Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(EnumOptions other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	private ExtensionSet<EnumOptions> get__Extensions() { }

	public bool get_AllowAlias() { }

	public bool get_Deprecated() { }

	public bool get_DeprecatedLegacyJsonFieldConflicts() { }

	public static MessageDescriptor get_Descriptor() { }

	public FeatureSet get_Features() { }

	public bool get_HasAllowAlias() { }

	public bool get_HasDeprecated() { }

	public bool get_HasDeprecatedLegacyJsonFieldConflicts() { }

	public static MessageParser<EnumOptions> get_Parser() { }

	public RepeatedField<UninterpretedOption> get_UninterpretedOption() { }

	public override TValue GetExtension(Extension<EnumOptions, TValue> extension) { }

	public override RepeatedField<TValue> GetExtension(RepeatedExtension<EnumOptions, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	public override RepeatedField<TValue> GetOrInitializeExtension(RepeatedExtension<EnumOptions, TValue> extension) { }

	public override bool HasExtension(Extension<EnumOptions, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(EnumOptions other) { }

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

	public void set_AllowAlias(bool value) { }

	public void set_Deprecated(bool value) { }

	public void set_DeprecatedLegacyJsonFieldConflicts(bool value) { }

	public void set_Features(FeatureSet value) { }

	public override void SetExtension(Extension<EnumOptions, TValue> extension, TValue value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

