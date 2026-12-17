namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ExtensionRangeOptions : IExtendableMessage<ExtensionRangeOptions>, IMessage<ExtensionRangeOptions>, IMessage, IEquatable<ExtensionRangeOptions>, IDeepCloneable<ExtensionRangeOptions>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ExtensionRangeOptions <.cctor>b__58_0() { }

	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	internal static class Types
	{
		[DebuggerDisplay("{ToString(),nq}")]
		internal sealed class Declaration : IMessage<Declaration>, IMessage, IEquatable<Declaration>, IDeepCloneable<Declaration>, IBufferMessage
		{
			[CompilerGenerated]
			private sealed class <>c
			{
				public static readonly <>c <>9; //Field offset: 0x0

				private static <>c() { }

				public <>c() { }

				internal Declaration <.cctor>b__68_0() { }

			}

			private static readonly MessageParser<Declaration> _parser; //Field offset: 0x0
			private static readonly int NumberDefaultValue; //Field offset: 0x8
			private static readonly string FullNameDefaultValue; //Field offset: 0x10
			private static readonly string TypeDefaultValue; //Field offset: 0x18
			private static readonly bool ReservedDefaultValue; //Field offset: 0x20
			private static readonly bool RepeatedDefaultValue; //Field offset: 0x21
			private UnknownFieldSet _unknownFields; //Field offset: 0x10
			private int _hasBits0; //Field offset: 0x18
			private int number_; //Field offset: 0x1C
			private string fullName_; //Field offset: 0x20
			private string type_; //Field offset: 0x28
			private bool reserved_; //Field offset: 0x30
			private bool repeated_; //Field offset: 0x31

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor
			{
				 get { } //Length: 204
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string FullName
			{
				 get { } //Length: 100
				 set { } //Length: 124
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasFullName
			{
				 get { } //Length: 16
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasNumber
			{
				 get { } //Length: 12
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasRepeated
			{
				 get { } //Length: 12
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasReserved
			{
				 get { } //Length: 12
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasType
			{
				 get { } //Length: 16
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int Number
			{
				 get { } //Length: 112
				 set { } //Length: 16
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<Declaration> Parser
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
			public bool Repeated
			{
				 get { } //Length: 112
				 set { } //Length: 24
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Reserved
			{
				 get { } //Length: 112
				 set { } //Length: 24
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string Type
			{
				 get { } //Length: 100
				 set { } //Length: 124
			}

			private static Declaration() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Declaration() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Declaration(Declaration other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int CalculateSize() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearFullName() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearNumber() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearRepeated() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearReserved() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearType() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override Declaration Clone() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(Declaration other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual bool Equals(object other) { }

			public static MessageDescriptor get_Descriptor() { }

			public string get_FullName() { }

			public bool get_HasFullName() { }

			public bool get_HasNumber() { }

			public bool get_HasRepeated() { }

			public bool get_HasReserved() { }

			public bool get_HasType() { }

			public int get_Number() { }

			public static MessageParser<Declaration> get_Parser() { }

			public bool get_Repeated() { }

			public bool get_Reserved() { }

			public string get_Type() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual int GetHashCode() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override void MergeFrom(Declaration other) { }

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

			public void set_FullName(string value) { }

			public void set_Number(int value) { }

			public void set_Repeated(bool value) { }

			public void set_Reserved(bool value) { }

			public void set_Type(string value) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual string ToString() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override void WriteTo(CodedOutputStream output) { }

		}

		internal enum VerificationState
		{
			Declaration = 0,
			Unverified = 1,
		}


	}

	private static readonly MessageParser<ExtensionRangeOptions> _parser; //Field offset: 0x0
	private static readonly FieldCodec<UninterpretedOption> _repeated_uninterpretedOption_codec; //Field offset: 0x8
	private static readonly FieldCodec<Declaration> _repeated_declaration_codec; //Field offset: 0x10
	private static readonly VerificationState VerificationDefaultValue; //Field offset: 0x18
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	internal ExtensionSet<ExtensionRangeOptions> _extensions; //Field offset: 0x18
	private int _hasBits0; //Field offset: 0x20
	private readonly RepeatedField<UninterpretedOption> uninterpretedOption_; //Field offset: 0x28
	private readonly RepeatedField<Declaration> declaration_; //Field offset: 0x30
	private FeatureSet features_; //Field offset: 0x38
	private VerificationState verification_; //Field offset: 0x40

	private ExtensionSet<ExtensionRangeOptions> _Extensions
	{
		private get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Declaration> Declaration
	{
		 get { } //Length: 8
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
	public bool HasVerification
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ExtensionRangeOptions> Parser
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VerificationState Verification
	{
		 get { } //Length: 112
		 set { } //Length: 20
	}

	private static ExtensionRangeOptions() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExtensionRangeOptions() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExtensionRangeOptions(ExtensionRangeOptions other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	public override void ClearExtension(Extension<ExtensionRangeOptions, TValue> extension) { }

	public override void ClearExtension(RepeatedExtension<ExtensionRangeOptions, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVerification() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override ExtensionRangeOptions Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(ExtensionRangeOptions other) { }

	private ExtensionSet<ExtensionRangeOptions> get__Extensions() { }

	public RepeatedField<Declaration> get_Declaration() { }

	public static MessageDescriptor get_Descriptor() { }

	public FeatureSet get_Features() { }

	public bool get_HasVerification() { }

	public static MessageParser<ExtensionRangeOptions> get_Parser() { }

	public RepeatedField<UninterpretedOption> get_UninterpretedOption() { }

	public VerificationState get_Verification() { }

	public override RepeatedField<TValue> GetExtension(RepeatedExtension<ExtensionRangeOptions, TValue> extension) { }

	public override TValue GetExtension(Extension<ExtensionRangeOptions, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	public override RepeatedField<TValue> GetOrInitializeExtension(RepeatedExtension<ExtensionRangeOptions, TValue> extension) { }

	public override bool HasExtension(Extension<ExtensionRangeOptions, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(ExtensionRangeOptions other) { }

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

	public void set_Features(FeatureSet value) { }

	public void set_Verification(VerificationState value) { }

	public override void SetExtension(Extension<ExtensionRangeOptions, TValue> extension, TValue value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

