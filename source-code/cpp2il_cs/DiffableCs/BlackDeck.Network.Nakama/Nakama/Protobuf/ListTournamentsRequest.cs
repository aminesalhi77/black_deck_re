namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ListTournamentsRequest : IMessage<ListTournamentsRequest>, IMessage, IEquatable<ListTournamentsRequest>, IDeepCloneable<ListTournamentsRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ListTournamentsRequest <.cctor>b__57_0() { }

	}

	private static readonly MessageParser<ListTournamentsRequest> _parser; //Field offset: 0x0
	public const int LimitFieldNumber = 6; //Field offset: 0x0
	public const int CategoryStartFieldNumber = 1; //Field offset: 0x0
	public const int EndTimeFieldNumber = 4; //Field offset: 0x0
	public const int CategoryEndFieldNumber = 2; //Field offset: 0x0
	public const int CursorFieldNumber = 8; //Field offset: 0x0
	public const int StartTimeFieldNumber = 3; //Field offset: 0x0
	private static readonly FieldCodec<Nullable`1<UInt32>> _single_categoryStart_codec; //Field offset: 0x8
	private static readonly FieldCodec<Nullable`1<UInt32>> _single_categoryEnd_codec; //Field offset: 0x10
	private static readonly FieldCodec<Nullable`1<UInt32>> _single_startTime_codec; //Field offset: 0x18
	private static readonly FieldCodec<Nullable`1<UInt32>> _single_endTime_codec; //Field offset: 0x20
	private static readonly FieldCodec<Nullable`1<Int32>> _single_limit_codec; //Field offset: 0x28
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private Nullable<UInt32> categoryStart_; //Field offset: 0x18
	private Nullable<UInt32> categoryEnd_; //Field offset: 0x20
	private Nullable<UInt32> startTime_; //Field offset: 0x28
	private Nullable<UInt32> endTime_; //Field offset: 0x30
	private Nullable<Int32> limit_; //Field offset: 0x38
	private string cursor_; //Field offset: 0x40

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Nullable<UInt32> CategoryEnd
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Nullable<UInt32> CategoryStart
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Cursor
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Nullable<UInt32> EndTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Nullable<Int32> Limit
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ListTournamentsRequest> Parser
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
	public Nullable<UInt32> StartTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static ListTournamentsRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ListTournamentsRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ListTournamentsRequest(ListTournamentsRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override ListTournamentsRequest Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(ListTournamentsRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public Nullable<UInt32> get_CategoryEnd() { }

	public Nullable<UInt32> get_CategoryStart() { }

	public string get_Cursor() { }

	public static MessageDescriptor get_Descriptor() { }

	public Nullable<UInt32> get_EndTime() { }

	public Nullable<Int32> get_Limit() { }

	public static MessageParser<ListTournamentsRequest> get_Parser() { }

	public Nullable<UInt32> get_StartTime() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(ListTournamentsRequest other) { }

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

	public void set_CategoryEnd(Nullable<UInt32> value) { }

	public void set_CategoryStart(Nullable<UInt32> value) { }

	public void set_Cursor(string value) { }

	public void set_EndTime(Nullable<UInt32> value) { }

	public void set_Limit(Nullable<Int32> value) { }

	public void set_StartTime(Nullable<UInt32> value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

