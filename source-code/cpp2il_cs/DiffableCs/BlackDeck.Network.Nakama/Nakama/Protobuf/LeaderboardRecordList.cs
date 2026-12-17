namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class LeaderboardRecordList : IMessage<LeaderboardRecordList>, IMessage, IEquatable<LeaderboardRecordList>, IDeepCloneable<LeaderboardRecordList>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal LeaderboardRecordList <.cctor>b__47_0() { }

	}

	private static readonly MessageParser<LeaderboardRecordList> _parser; //Field offset: 0x0
	public const int RecordsFieldNumber = 1; //Field offset: 0x0
	public const int OwnerRecordsFieldNumber = 2; //Field offset: 0x0
	public const int NextCursorFieldNumber = 3; //Field offset: 0x0
	public const int PrevCursorFieldNumber = 4; //Field offset: 0x0
	public const int RankCountFieldNumber = 5; //Field offset: 0x0
	private static readonly FieldCodec<LeaderboardRecord> _repeated_records_codec; //Field offset: 0x8
	private static readonly FieldCodec<LeaderboardRecord> _repeated_ownerRecords_codec; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<LeaderboardRecord> records_; //Field offset: 0x18
	private readonly RepeatedField<LeaderboardRecord> ownerRecords_; //Field offset: 0x20
	private string nextCursor_; //Field offset: 0x28
	private string prevCursor_; //Field offset: 0x30
	private long rankCount_; //Field offset: 0x38

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string NextCursor
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<LeaderboardRecord> OwnerRecords
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LeaderboardRecordList> Parser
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
	public string PrevCursor
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long RankCount
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<LeaderboardRecord> Records
	{
		 get { } //Length: 8
	}

	private static LeaderboardRecordList() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LeaderboardRecordList() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LeaderboardRecordList(LeaderboardRecordList other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override LeaderboardRecordList Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(LeaderboardRecordList other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public string get_NextCursor() { }

	public RepeatedField<LeaderboardRecord> get_OwnerRecords() { }

	public static MessageParser<LeaderboardRecordList> get_Parser() { }

	public string get_PrevCursor() { }

	public long get_RankCount() { }

	public RepeatedField<LeaderboardRecord> get_Records() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(LeaderboardRecordList other) { }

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

	public void set_NextCursor(string value) { }

	public void set_PrevCursor(string value) { }

	public void set_RankCount(long value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

