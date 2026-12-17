namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class EnumDescriptorProto : IMessage<EnumDescriptorProto>, IMessage, IEquatable<EnumDescriptorProto>, IDeepCloneable<EnumDescriptorProto>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal EnumDescriptorProto <.cctor>b__62_0() { }

	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	internal static class Types
	{
		[DebuggerDisplay("{ToString(),nq}")]
		internal sealed class EnumReservedRange : IMessage<EnumReservedRange>, IMessage, IEquatable<EnumReservedRange>, IDeepCloneable<EnumReservedRange>, IBufferMessage
		{
			[CompilerGenerated]
			private sealed class <>c
			{
				public static readonly <>c <>9; //Field offset: 0x0

				private static <>c() { }

				public <>c() { }

				internal EnumReservedRange <.cctor>b__41_0() { }

			}

			private static readonly MessageParser<EnumReservedRange> _parser; //Field offset: 0x0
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
			public static MessageParser<EnumReservedRange> Parser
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

			private static EnumReservedRange() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EnumReservedRange() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EnumReservedRange(EnumReservedRange other) { }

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
			public override EnumReservedRange Clone() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(EnumReservedRange other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual bool Equals(object other) { }

			public static MessageDescriptor get_Descriptor() { }

			public int get_End() { }

			public bool get_HasEnd() { }

			public bool get_HasStart() { }

			public static MessageParser<EnumReservedRange> get_Parser() { }

			public int get_Start() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual int GetHashCode() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override void MergeFrom(EnumReservedRange other) { }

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

	private static readonly MessageParser<EnumDescriptorProto> _parser; //Field offset: 0x0
	private static readonly string NameDefaultValue; //Field offset: 0x8
	private static readonly FieldCodec<EnumValueDescriptorProto> _repeated_value_codec; //Field offset: 0x10
	private static readonly FieldCodec<EnumReservedRange> _repeated_reservedRange_codec; //Field offset: 0x18
	private static readonly FieldCodec<String> _repeated_reservedName_codec; //Field offset: 0x20
	private static readonly SymbolVisibility VisibilityDefaultValue; //Field offset: 0x28
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private int _hasBits0; //Field offset: 0x18
	private string name_; //Field offset: 0x20
	private readonly RepeatedField<EnumValueDescriptorProto> value_; //Field offset: 0x28
	private EnumOptions options_; //Field offset: 0x30
	private readonly RepeatedField<EnumReservedRange> reservedRange_; //Field offset: 0x38
	private readonly RepeatedField<String> reservedName_; //Field offset: 0x40
	private SymbolVisibility visibility_; //Field offset: 0x48

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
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
	public EnumOptions Options
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EnumDescriptorProto> Parser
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
	public RepeatedField<EnumReservedRange> ReservedRange
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EnumValueDescriptorProto> Value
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

	private static EnumDescriptorProto() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnumDescriptorProto() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnumDescriptorProto(EnumDescriptorProto other) { }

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
	public override EnumDescriptorProto Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(EnumDescriptorProto other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public bool get_HasName() { }

	public bool get_HasVisibility() { }

	public string get_Name() { }

	public EnumOptions get_Options() { }

	public static MessageParser<EnumDescriptorProto> get_Parser() { }

	public RepeatedField<String> get_ReservedName() { }

	public RepeatedField<EnumReservedRange> get_ReservedRange() { }

	public RepeatedField<EnumValueDescriptorProto> get_Value() { }

	public SymbolVisibility get_Visibility() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(EnumDescriptorProto other) { }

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

	public void set_Options(EnumOptions value) { }

	public void set_Visibility(SymbolVisibility value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

