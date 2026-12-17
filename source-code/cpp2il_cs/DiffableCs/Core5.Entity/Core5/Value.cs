namespace Core5;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class Value : IMessage<Value>, IMessage, IEquatable<Value>, IDeepCloneable<Value>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal Value <.cctor>b__100_0() { }

	}

	internal enum KindOneofCase
	{
		None = 0,
		ValueBool = 1,
		ValueInt = 2,
		ValueDouble = 3,
		ValueString = 4,
		ValueDate = 5,
		ValueEntity = 6,
		ValueList = 7,
	}

	private static readonly MessageParser<Value> _parser; //Field offset: 0x0
	public const int ValueBoolFieldNumber = 1; //Field offset: 0x0
	public const int ValueIntFieldNumber = 2; //Field offset: 0x0
	public const int ValueDoubleFieldNumber = 3; //Field offset: 0x0
	public const int ValueStringFieldNumber = 4; //Field offset: 0x0
	public const int ValueDateFieldNumber = 5; //Field offset: 0x0
	public const int ValueEntityFieldNumber = 6; //Field offset: 0x0
	public const int ValueListFieldNumber = 7; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private object kind_; //Field offset: 0x18
	private KindOneofCase kindCase_; //Field offset: 0x20
	private int _hashCodeCache; //Field offset: 0x24

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasValueBool
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasValueDouble
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasValueInt
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasValueString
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
	public bool ValueBool
	{
		 get { } //Length: 140
		 set { } //Length: 120
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp ValueDate
	{
		 get { } //Length: 108
		 set { } //Length: 140
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double ValueDouble
	{
		 get { } //Length: 128
		 set { } //Length: 116
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Entity ValueEntity
	{
		 get { } //Length: 108
		 set { } //Length: 56
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ValueInt
	{
		 get { } //Length: 132
		 set { } //Length: 116
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public List ValueList
	{
		 get { } //Length: 108
		 set { } //Length: 56
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ValueString
	{
		 get { } //Length: 128
		 set { } //Length: 136
	}

	private static Value() { }

	[NullableContext(1)]
	public Value(object value) { }

	public Value(bool value) { }

	public Value(int value) { }

	public Value(uint value) { }

	public Value(long value) { }

	public Value(float value) { }

	[NullableContext(1)]
	public Value(string value) { }

	public Value(DateTime value) { }

	public Value(double value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Value(Value other) { }

	[NullableContext(1)]
	public Value(Entity entity) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Value() { }

	[NullableContext(1)]
	public Value(List list) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearKind() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearValueBool() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearValueDouble() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearValueInt() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearValueString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override Value Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(Value other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	[NullableContext(1)]
	public static Value FromJson(string json) { }

	public static MessageDescriptor get_Descriptor() { }

	public bool get_HasValueBool() { }

	public bool get_HasValueDouble() { }

	public bool get_HasValueInt() { }

	public bool get_HasValueString() { }

	public KindOneofCase get_KindCase() { }

	public static MessageParser<Value> get_Parser() { }

	public bool get_ValueBool() { }

	public Timestamp get_ValueDate() { }

	public double get_ValueDouble() { }

	public Entity get_ValueEntity() { }

	public long get_ValueInt() { }

	public List get_ValueList() { }

	public string get_ValueString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	public int GetHashCodeWithCache(bool recalculate = false) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(Value other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	[NullableContext(1)]
	public static Value op_Implicit(string value) { }

	[NullableContext(1)]
	public static Value op_Implicit(DateTime value) { }

	[NullableContext(1)]
	public static bool op_Implicit(Value value) { }

	[NullableContext(1)]
	public static DateTime op_Implicit(Value value) { }

	[NullableContext(1)]
	public static int op_Implicit(Value value) { }

	[NullableContext(1)]
	public static uint op_Implicit(Value value) { }

	[NullableContext(1)]
	public static Value op_Implicit(double value) { }

	[NullableContext(1)]
	public static long op_Implicit(Value value) { }

	[NullableContext(1)]
	public static string op_Implicit(Value value) { }

	[NullableContext(1)]
	public static float op_Implicit(Value value) { }

	[NullableContext(1)]
	public static double op_Implicit(Value value) { }

	[NullableContext(1)]
	public static Value op_Implicit(float value) { }

	[NullableContext(1)]
	public static Value op_Implicit(bool value) { }

	[NullableContext(1)]
	public static Value op_Implicit(uint value) { }

	[NullableContext(1)]
	public static Value op_Implicit(int value) { }

	[NullableContext(1)]
	public static Value op_Implicit(long value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ValueBool(bool value) { }

	public void set_ValueDate(Timestamp value) { }

	public void set_ValueDouble(double value) { }

	public void set_ValueEntity(Entity value) { }

	public void set_ValueInt(long value) { }

	public void set_ValueList(List value) { }

	public void set_ValueString(string value) { }

	[NullableContext(1)]
	public string ToJson(bool formated) { }

	[NullableContext(1)]
	public object ToObject() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

