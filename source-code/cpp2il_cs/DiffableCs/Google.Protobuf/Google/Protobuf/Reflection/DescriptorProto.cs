namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class DescriptorProto : IMessage<DescriptorProto>, IMessage, IEquatable<DescriptorProto>, IDeepCloneable<DescriptorProto>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DescriptorProto <.cctor>b__87_0() { }

	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	internal static class Types
	{
		[DebuggerDisplay("{ToString(),nq}")]
		internal sealed class ExtensionRange : IMessage<ExtensionRange>, IMessage, IEquatable<ExtensionRange>, IDeepCloneable<ExtensionRange>, IBufferMessage
		{
			[CompilerGenerated]
			private sealed class <>c
			{
				public static readonly <>c <>9; //Field offset: 0x0

				private static <>c() { }

				public <>c() { }

				internal ExtensionRange <.cctor>b__46_0() { }

			}

			private static readonly MessageParser<ExtensionRange> _parser; //Field offset: 0x0
			private static readonly int StartDefaultValue; //Field offset: 0x8
			private static readonly int EndDefaultValue; //Field offset: 0xC
			private UnknownFieldSet _unknownFields; //Field offset: 0x10
			private int _hasBits0; //Field offset: 0x18
			private int start_; //Field offset: 0x1C
			private int end_; //Field offset: 0x20
			private ExtensionRangeOptions options_; //Field offset: 0x28

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor
			{
				 get { } //Length: 204
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int End
			{
				 get { } //Length: 112
				 set { } //Length: 20
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasEnd
			{
				 get { } //Length: 12
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasStart
			{
				 get { } //Length: 12
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ExtensionRangeOptions Options
			{
				 get { } //Length: 8
				 set { } //Length: 8
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<ExtensionRange> Parser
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
			public int Start
			{
				 get { } //Length: 112
				 set { } //Length: 16
			}

			private static ExtensionRange() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ExtensionRange(ExtensionRange other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ExtensionRange() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int CalculateSize() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearEnd() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearStart() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override ExtensionRange Clone() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(ExtensionRange other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual bool Equals(object other) { }

			public static MessageDescriptor get_Descriptor() { }

			public int get_End() { }

			public bool get_HasEnd() { }

			public bool get_HasStart() { }

			public ExtensionRangeOptions get_Options() { }

			public static MessageParser<ExtensionRange> get_Parser() { }

			public int get_Start() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual int GetHashCode() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override void MergeFrom(ExtensionRange other) { }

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

			public void set_End(int value) { }

			public void set_Options(ExtensionRangeOptions value) { }

			public void set_Start(int value) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual string ToString() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override void WriteTo(CodedOutputStream output) { }

		}

		[DebuggerDisplay("{ToString(),nq}")]
		internal sealed class ReservedRange : IMessage<ReservedRange>, IMessage, IEquatable<ReservedRange>, IDeepCloneable<ReservedRange>, IBufferMessage
		{
			[CompilerGenerated]
			private sealed class <>c
			{
				public static readonly <>c <>9; //Field offset: 0x0

				private static <>c() { }

				public <>c() { }

				internal ReservedRange <.cctor>b__41_0() { }

			}

			private static readonly MessageParser<ReservedRange> _parser; //Field offset: 0x0
			private static readonly int StartDefaultValue; //Field offset: 0x8
			private static readonly int EndDefaultValue; //Field offset: 0xC
			private UnknownFieldSet _unknownFields; //Field offset: 0x10
			private int _hasBits0; //Field offset: 0x18
			private int start_; //Field offset: 0x1C
			private int end_; //Field offset: 0x20

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor
			{
				 get { } //Length: 204
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int End
			{
				 get { } //Length: 112
				 set { } //Length: 20
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasEnd
			{
				 get { } //Length: 12
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasStart
			{
				 get { } //Length: 12
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<ReservedRange> Parser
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
			public int Start
			{
				 get { } //Length: 112
				 set { } //Length: 16
			}

			private static ReservedRange() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ReservedRange() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ReservedRange(ReservedRange other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int CalculateSize() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearEnd() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearStart() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override ReservedRange Clone() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(ReservedRange other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual bool Equals(object other) { }

			public static MessageDescriptor get_Descriptor() { }

			public int get_End() { }

			public bool get_HasEnd() { }

			public bool get_HasStart() { }

			public static MessageParser<ReservedRange> get_Parser() { }

			public int get_Start() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual int GetHashCode() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override void MergeFrom(ReservedRange other) { }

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

			public void set_End(int value) { }

			public void set_Start(int value) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual string ToString() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override void WriteTo(CodedOutputStream output) { }

		}


	}

	private static readonly MessageParser<DescriptorProto> _parser; //Field offset: 0x0
	private static readonly string NameDefaultValue; //Field offset: 0x8
	private static readonly FieldCodec<FieldDescriptorProto> _repeated_field_codec; //Field offset: 0x10
	private static readonly FieldCodec<FieldDescriptorProto> _repeated_extension_codec; //Field offset: 0x18
	private static readonly FieldCodec<DescriptorProto> _repeated_nestedType_codec; //Field offset: 0x20
	private static readonly FieldCodec<EnumDescriptorProto> _repeated_enumType_codec; //Field offset: 0x28
	private static readonly FieldCodec<ExtensionRange> _repeated_extensionRange_codec; //Field offset: 0x30
	private static readonly FieldCodec<OneofDescriptorProto> _repeated_oneofDecl_codec; //Field offset: 0x38
	private static readonly FieldCodec<ReservedRange> _repeated_reservedRange_codec; //Field offset: 0x40
	private static readonly FieldCodec<String> _repeated_reservedName_codec; //Field offset: 0x48
	private static readonly SymbolVisibility VisibilityDefaultValue; //Field offset: 0x50
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private int _hasBits0; //Field offset: 0x18
	private string name_; //Field offset: 0x20
	private readonly RepeatedField<FieldDescriptorProto> field_; //Field offset: 0x28
	private readonly RepeatedField<FieldDescriptorProto> extension_; //Field offset: 0x30
	private readonly RepeatedField<DescriptorProto> nestedType_; //Field offset: 0x38
	private readonly RepeatedField<EnumDescriptorProto> enumType_; //Field offset: 0x40
	private readonly RepeatedField<ExtensionRange> extensionRange_; //Field offset: 0x48
	private readonly RepeatedField<OneofDescriptorProto> oneofDecl_; //Field offset: 0x50
	private MessageOptions options_; //Field offset: 0x58
	private readonly RepeatedField<ReservedRange> reservedRange_; //Field offset: 0x60
	private readonly RepeatedField<String> reservedName_; //Field offset: 0x68
	private SymbolVisibility visibility_; //Field offset: 0x70

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EnumDescriptorProto> EnumType
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FieldDescriptorProto> Extension
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ExtensionRange> ExtensionRange
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FieldDescriptorProto> Field
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasName
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasVisibility
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Name
	{
		 get { } //Length: 100
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DescriptorProto> NestedType
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OneofDescriptorProto> OneofDecl
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MessageOptions Options
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DescriptorProto> Parser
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
	public RepeatedField<String> ReservedName
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ReservedRange> ReservedRange
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SymbolVisibility Visibility
	{
		 get { } //Length: 112
		 set { } //Length: 20
	}

	private static DescriptorProto() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DescriptorProto(DescriptorProto other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DescriptorProto() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearName() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVisibility() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override DescriptorProto Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(DescriptorProto other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<EnumDescriptorProto> get_EnumType() { }

	public RepeatedField<FieldDescriptorProto> get_Extension() { }

	public RepeatedField<ExtensionRange> get_ExtensionRange() { }

	public RepeatedField<FieldDescriptorProto> get_Field() { }

	public bool get_HasName() { }

	public bool get_HasVisibility() { }

	public string get_Name() { }

	public RepeatedField<DescriptorProto> get_NestedType() { }

	public RepeatedField<OneofDescriptorProto> get_OneofDecl() { }

	public MessageOptions get_Options() { }

	public static MessageParser<DescriptorProto> get_Parser() { }

	public RepeatedField<String> get_ReservedName() { }

	public RepeatedField<ReservedRange> get_ReservedRange() { }

	public SymbolVisibility get_Visibility() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(DescriptorProto other) { }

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

	public void set_Name(string value) { }

	public void set_Options(MessageOptions value) { }

	public void set_Visibility(SymbolVisibility value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

