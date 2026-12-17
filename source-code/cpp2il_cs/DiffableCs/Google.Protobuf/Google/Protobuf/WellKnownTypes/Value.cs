namespace Google.Protobuf.WellKnownTypes;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class Value : IMessage<Value>, IMessage, IEquatable<Value>, IDeepCloneable<Value>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal Value <.cctor>b__70_0() { }

	}

	internal enum KindOneofCase
	{
		None = 0,
		NullValue = 1,
		NumberValue = 2,
		StringValue = 3,
		BoolValue = 4,
		StructValue = 5,
		ListValue = 6,
	}

	private static readonly MessageParser<Value> _parser; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private object kind_; //Field offset: 0x18
	private KindOneofCase kindCase_; //Field offset: 0x20

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool BoolValue
	{
		 get { } //Length: 140
		 set { } //Length: 120
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBoolValue
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNullValue
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumberValue
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStringValue
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KindOneofCase KindCase
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ListValue ListValue
	{
		 get { } //Length: 108
		 set { } //Length: 56
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NullValue NullValue
	{
		 get { } //Length: 132
		 set { } //Length: 116
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double NumberValue
	{
		 get { } //Length: 128
		 set { } //Length: 116
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Value> Parser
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
	public string StringValue
	{
		 get { } //Length: 128
		 set { } //Length: 136
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Struct StructValue
	{
		 get { } //Length: 108
		 set { } //Length: 56
	}

	private static Value() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Value() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Value(Value other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBoolValue() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearKind() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNullValue() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumberValue() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStringValue() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override Value Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(Value other) { }

	public static Value ForBool(bool value) { }

	public static Value ForList(Value[] values) { }

	public static Value ForNull() { }

	public static Value ForNumber(double value) { }

	public static Value ForString(string value) { }

	public static Value ForStruct(Struct value) { }

	public bool get_BoolValue() { }

	public static MessageDescriptor get_Descriptor() { }

	public bool get_HasBoolValue() { }

	public bool get_HasNullValue() { }

	public bool get_HasNumberValue() { }

	public bool get_HasStringValue() { }

	public KindOneofCase get_KindCase() { }

	public ListValue get_ListValue() { }

	public NullValue get_NullValue() { }

	public double get_NumberValue() { }

	public static MessageParser<Value> get_Parser() { }

	public string get_StringValue() { }

	public Struct get_StructValue() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(Value other) { }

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

	public void set_BoolValue(bool value) { }

	public void set_ListValue(ListValue value) { }

	public void set_NullValue(NullValue value) { }

	public void set_NumberValue(double value) { }

	public void set_StringValue(string value) { }

	public void set_StructValue(Struct value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

