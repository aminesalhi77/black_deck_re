namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class EnumValueOptions : IExtendableMessage<EnumValueOptions>, IMessage<EnumValueOptions>, IMessage, IEquatable<EnumValueOptions>, IDeepCloneable<EnumValueOptions>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal EnumValueOptions <.cctor>b__66_0() { }

	}

	private static readonly MessageParser<EnumValueOptions> _parser; //Field offset: 0x0
	private static readonly bool DeprecatedDefaultValue; //Field offset: 0x8
	private static readonly bool DebugRedactDefaultValue; //Field offset: 0x9
	private static readonly FieldCodec<UninterpretedOption> _repeated_uninterpretedOption_codec; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	internal ExtensionSet<EnumValueOptions> _extensions; //Field offset: 0x18
	private int _hasBits0; //Field offset: 0x20
	private bool deprecated_; //Field offset: 0x24
	private FeatureSet features_; //Field offset: 0x28
	private bool debugRedact_; //Field offset: 0x30
	private FeatureSupport featureSupport_; //Field offset: 0x38
	private readonly RepeatedField<UninterpretedOption> uninterpretedOption_; //Field offset: 0x40

	private ExtensionSet<EnumValueOptions> _Extensions
	{
		private get { } //Length: 8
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
	public static MessageParser<EnumValueOptions> Parser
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

	private static EnumValueOptions() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnumValueOptions() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnumValueOptions(EnumValueOptions other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDebugRedact() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecated() { }

	public override void ClearExtension(Extension<EnumValueOptions, TValue> extension) { }

	public override void ClearExtension(RepeatedExtension<EnumValueOptions, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override EnumValueOptions Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(EnumValueOptions other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	private ExtensionSet<EnumValueOptions> get__Extensions() { }

	public bool get_DebugRedact() { }

	public bool get_Deprecated() { }

	public static MessageDescriptor get_Descriptor() { }

	public FeatureSet get_Features() { }

	public FeatureSupport get_FeatureSupport() { }

	public bool get_HasDebugRedact() { }

	public bool get_HasDeprecated() { }

	public static MessageParser<EnumValueOptions> get_Parser() { }

	public RepeatedField<UninterpretedOption> get_UninterpretedOption() { }

	public override RepeatedField<TValue> GetExtension(RepeatedExtension<EnumValueOptions, TValue> extension) { }

	public override TValue GetExtension(Extension<EnumValueOptions, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	public override RepeatedField<TValue> GetOrInitializeExtension(RepeatedExtension<EnumValueOptions, TValue> extension) { }

	public override bool HasExtension(Extension<EnumValueOptions, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(EnumValueOptions other) { }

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

	public void set_DebugRedact(bool value) { }

	public void set_Deprecated(bool value) { }

	public void set_Features(FeatureSet value) { }

	public void set_FeatureSupport(FeatureSupport value) { }

	public override void SetExtension(Extension<EnumValueOptions, TValue> extension, TValue value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

