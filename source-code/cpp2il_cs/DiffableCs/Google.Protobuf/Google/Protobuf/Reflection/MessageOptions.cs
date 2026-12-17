namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class MessageOptions : IExtendableMessage<MessageOptions>, IMessage<MessageOptions>, IMessage, IEquatable<MessageOptions>, IDeepCloneable<MessageOptions>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal MessageOptions <.cctor>b__88_0() { }

	}

	private static readonly MessageParser<MessageOptions> _parser; //Field offset: 0x0
	private static readonly bool MessageSetWireFormatDefaultValue; //Field offset: 0x8
	private static readonly bool NoStandardDescriptorAccessorDefaultValue; //Field offset: 0x9
	private static readonly bool DeprecatedDefaultValue; //Field offset: 0xA
	private static readonly bool MapEntryDefaultValue; //Field offset: 0xB
	private static readonly bool DeprecatedLegacyJsonFieldConflictsDefaultValue; //Field offset: 0xC
	private static readonly FieldCodec<UninterpretedOption> _repeated_uninterpretedOption_codec; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	internal ExtensionSet<MessageOptions> _extensions; //Field offset: 0x18
	private int _hasBits0; //Field offset: 0x20
	private bool messageSetWireFormat_; //Field offset: 0x24
	private bool noStandardDescriptorAccessor_; //Field offset: 0x25
	private bool deprecated_; //Field offset: 0x26
	private bool mapEntry_; //Field offset: 0x27
	private bool deprecatedLegacyJsonFieldConflicts_; //Field offset: 0x28
	private FeatureSet features_; //Field offset: 0x30
	private readonly RepeatedField<UninterpretedOption> uninterpretedOption_; //Field offset: 0x38

	private ExtensionSet<MessageOptions> _Extensions
	{
		private get { } //Length: 8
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
	public bool HasMapEntry
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMessageSetWireFormat
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNoStandardDescriptorAccessor
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool MapEntry
	{
		 get { } //Length: 112
		 set { } //Length: 24
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool MessageSetWireFormat
	{
		 get { } //Length: 112
		 set { } //Length: 24
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NoStandardDescriptorAccessor
	{
		 get { } //Length: 112
		 set { } //Length: 24
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MessageOptions> Parser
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

	private static MessageOptions() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MessageOptions() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MessageOptions(MessageOptions other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecated() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public void ClearDeprecatedLegacyJsonFieldConflicts() { }

	public override void ClearExtension(Extension<MessageOptions, TValue> extension) { }

	public override void ClearExtension(RepeatedExtension<MessageOptions, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMapEntry() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMessageSetWireFormat() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNoStandardDescriptorAccessor() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override MessageOptions Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(MessageOptions other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	private ExtensionSet<MessageOptions> get__Extensions() { }

	public bool get_Deprecated() { }

	public bool get_DeprecatedLegacyJsonFieldConflicts() { }

	public static MessageDescriptor get_Descriptor() { }

	public FeatureSet get_Features() { }

	public bool get_HasDeprecated() { }

	public bool get_HasDeprecatedLegacyJsonFieldConflicts() { }

	public bool get_HasMapEntry() { }

	public bool get_HasMessageSetWireFormat() { }

	public bool get_HasNoStandardDescriptorAccessor() { }

	public bool get_MapEntry() { }

	public bool get_MessageSetWireFormat() { }

	public bool get_NoStandardDescriptorAccessor() { }

	public static MessageParser<MessageOptions> get_Parser() { }

	public RepeatedField<UninterpretedOption> get_UninterpretedOption() { }

	public override RepeatedField<TValue> GetExtension(RepeatedExtension<MessageOptions, TValue> extension) { }

	public override TValue GetExtension(Extension<MessageOptions, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	public override RepeatedField<TValue> GetOrInitializeExtension(RepeatedExtension<MessageOptions, TValue> extension) { }

	public override bool HasExtension(Extension<MessageOptions, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(MessageOptions other) { }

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

	public void set_Deprecated(bool value) { }

	public void set_DeprecatedLegacyJsonFieldConflicts(bool value) { }

	public void set_Features(FeatureSet value) { }

	public void set_MapEntry(bool value) { }

	public void set_MessageSetWireFormat(bool value) { }

	public void set_NoStandardDescriptorAccessor(bool value) { }

	public override void SetExtension(Extension<MessageOptions, TValue> extension, TValue value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

