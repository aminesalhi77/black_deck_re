namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class LeaderboardRecord : IMessage<LeaderboardRecord>, IMessage, IEquatable<LeaderboardRecord>, IDeepCloneable<LeaderboardRecord>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal LeaderboardRecord <.cctor>b__83_0() { }

	}

	private static readonly MessageParser<LeaderboardRecord> _parser; //Field offset: 0x0
	public const int RankFieldNumber = 11; //Field offset: 0x0
	public const int ExpiryTimeFieldNumber = 10; //Field offset: 0x0
	public const int UpdateTimeFieldNumber = 9; //Field offset: 0x0
	public const int CreateTimeFieldNumber = 8; //Field offset: 0x0
	public const int MetadataFieldNumber = 7; //Field offset: 0x0
	public const int MaxNumScoreFieldNumber = 12; //Field offset: 0x0
	public const int SubscoreFieldNumber = 5; //Field offset: 0x0
	public const int ScoreFieldNumber = 4; //Field offset: 0x0
	public const int NumScoreFieldNumber = 6; //Field offset: 0x0
	public const int UsernameFieldNumber = 3; //Field offset: 0x0
	public const int OwnerIdFieldNumber = 2; //Field offset: 0x0
	public const int LeaderboardIdFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<String> _single_username_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string leaderboardId_; //Field offset: 0x18
	private string ownerId_; //Field offset: 0x20
	private string username_; //Field offset: 0x28
	private long score_; //Field offset: 0x30
	private long subscore_; //Field offset: 0x38
	private int numScore_; //Field offset: 0x40
	private string metadata_; //Field offset: 0x48
	private Timestamp createTime_; //Field offset: 0x50
	private Timestamp updateTime_; //Field offset: 0x58
	private Timestamp expiryTime_; //Field offset: 0x60
	private long rank_; //Field offset: 0x68
	private uint maxNumScore_; //Field offset: 0x70

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp CreateTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp ExpiryTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string LeaderboardId
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MaxNumScore
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Metadata
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NumScore
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string OwnerId
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LeaderboardRecord> Parser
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
	public long Rank
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Score
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Subscore
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp UpdateTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Username
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static LeaderboardRecord() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LeaderboardRecord() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LeaderboardRecord(LeaderboardRecord other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override LeaderboardRecord Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(LeaderboardRecord other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public Timestamp get_CreateTime() { }

	public static MessageDescriptor get_Descriptor() { }

	public Timestamp get_ExpiryTime() { }

	public string get_LeaderboardId() { }

	public uint get_MaxNumScore() { }

	public string get_Metadata() { }

	public int get_NumScore() { }

	public string get_OwnerId() { }

	public static MessageParser<LeaderboardRecord> get_Parser() { }

	public long get_Rank() { }

	public long get_Score() { }

	public long get_Subscore() { }

	public Timestamp get_UpdateTime() { }

	public string get_Username() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(LeaderboardRecord other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_CreateTime(Timestamp value) { }

	public void set_ExpiryTime(Timestamp value) { }

	public void set_LeaderboardId(string value) { }

	public void set_MaxNumScore(uint value) { }

	public void set_Metadata(string value) { }

	public void set_NumScore(int value) { }

	public void set_OwnerId(string value) { }

	public void set_Rank(long value) { }

	public void set_Score(long value) { }

	public void set_Subscore(long value) { }

	public void set_UpdateTime(Timestamp value) { }

	public void set_Username(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

