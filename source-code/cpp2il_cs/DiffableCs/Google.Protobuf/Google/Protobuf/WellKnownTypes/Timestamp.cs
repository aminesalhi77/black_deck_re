namespace Google.Protobuf.WellKnownTypes;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class Timestamp : IMessage<Timestamp>, IMessage, IEquatable<Timestamp>, IDeepCloneable<Timestamp>, IBufferMessage, ICustomDiagnosticMessage, IComparable<Timestamp>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal Timestamp <.cctor>b__55_0() { }

	}

	private static readonly MessageParser<Timestamp> _parser; //Field offset: 0x0
	private static readonly DateTime UnixEpoch; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private long seconds_; //Field offset: 0x18
	private int nanos_; //Field offset: 0x20

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Nanos
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Timestamp> Parser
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
	public long Seconds
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static Timestamp() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp(Timestamp other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override Timestamp Clone() { }

	public override int CompareTo(Timestamp other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(Timestamp other) { }

	public static Timestamp FromDateTime(DateTime dateTime) { }

	public static Timestamp FromDateTimeOffset(DateTimeOffset dateTimeOffset) { }

	public static MessageDescriptor get_Descriptor() { }

	public int get_Nanos() { }

	public static MessageParser<Timestamp> get_Parser() { }

	public long get_Seconds() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	private static bool IsNormalized(long seconds, int nanoseconds) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(Timestamp other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	internal static Timestamp Normalize(long seconds, int nanoseconds) { }

	public static Timestamp op_Addition(Timestamp lhs, Duration rhs) { }

	public static bool op_Equality(Timestamp a, Timestamp b) { }

	public static bool op_GreaterThan(Timestamp a, Timestamp b) { }

	public static bool op_GreaterThanOrEqual(Timestamp a, Timestamp b) { }

	public static bool op_Inequality(Timestamp a, Timestamp b) { }

	public static bool op_LessThan(Timestamp a, Timestamp b) { }

	public static bool op_LessThanOrEqual(Timestamp a, Timestamp b) { }

	public static Timestamp op_Subtraction(Timestamp lhs, Duration rhs) { }

	public static Duration op_Subtraction(Timestamp lhs, Timestamp rhs) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Nanos(int value) { }

	public void set_Seconds(long value) { }

	public DateTime ToDateTime() { }

	public DateTimeOffset ToDateTimeOffset() { }

	public override string ToDiagnosticString() { }

	internal static string ToJson(long seconds, int nanoseconds, bool diagnosticOnly) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

