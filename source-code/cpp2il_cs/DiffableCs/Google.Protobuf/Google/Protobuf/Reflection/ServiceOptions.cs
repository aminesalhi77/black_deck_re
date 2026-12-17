namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ServiceOptions : IExtendableMessage<ServiceOptions>, IMessage<ServiceOptions>, IMessage, IEquatable<ServiceOptions>, IDeepCloneable<ServiceOptions>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ServiceOptions <.cctor>b__52_0() { }

	}

	private static readonly MessageParser<ServiceOptions> _parser; //Field offset: 0x0
	private static readonly bool DeprecatedDefaultValue; //Field offset: 0x8
	private static readonly FieldCodec<UninterpretedOption> _repeated_uninterpretedOption_codec; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	internal ExtensionSet<ServiceOptions> _extensions; //Field offset: 0x18
	private int _hasBits0; //Field offset: 0x20
	private FeatureSet features_; //Field offset: 0x28
	private bool deprecated_; //Field offset: 0x30
	private readonly RepeatedField<UninterpretedOption> uninterpretedOption_; //Field offset: 0x38

	private ExtensionSet<ServiceOptions> _Extensions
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
	public static MessageParser<ServiceOptions> Parser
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

	private static ServiceOptions() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ServiceOptions() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ServiceOptions(ServiceOptions other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecated() { }

	public override void ClearExtension(Extension<ServiceOptions, TValue> extension) { }

	public override void ClearExtension(RepeatedExtension<ServiceOptions, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override ServiceOptions Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(ServiceOptions other) { }

	private ExtensionSet<ServiceOptions> get__Extensions() { }

	public bool get_Deprecated() { }

	public static MessageDescriptor get_Descriptor() { }

	public FeatureSet get_Features() { }

	public bool get_HasDeprecated() { }

	public static MessageParser<ServiceOptions> get_Parser() { }

	public RepeatedField<UninterpretedOption> get_UninterpretedOption() { }

	public override RepeatedField<TValue> GetExtension(RepeatedExtension<ServiceOptions, TValue> extension) { }

	public override TValue GetExtension(Extension<ServiceOptions, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	public override RepeatedField<TValue> GetOrInitializeExtension(RepeatedExtension<ServiceOptions, TValue> extension) { }

	public override bool HasExtension(Extension<ServiceOptions, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(ServiceOptions other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Deprecated(bool value) { }

	public void set_Features(FeatureSet value) { }

	public override void SetExtension(Extension<ServiceOptions, TValue> extension, TValue value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

