namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class WriteLeaderboardRecordRequest : IMessage<WriteLeaderboardRecordRequest>, IMessage, IEquatable<WriteLeaderboardRecordRequest>, IDeepCloneable<WriteLeaderboardRecordRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal WriteLeaderboardRecordRequest <.cctor>b__33_0() { }

	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	internal static class Types
	{
		[DebuggerDisplay("{ToString(),nq}")]
		internal sealed class LeaderboardRecordWrite : IMessage<LeaderboardRecordWrite>, IMessage, IEquatable<LeaderboardRecordWrite>, IDeepCloneable<LeaderboardRecordWrite>, IBufferMessage
		{
			[CompilerGenerated]
			private sealed class <>c
			{
				public static readonly <>c <>9; //Field offset: 0x0

				private static <>c() { }

				public <>c() { }

				internal LeaderboardRecordWrite <.cctor>b__42_0() { }

			}

			private static readonly MessageParser<LeaderboardRecordWrite> _parser; //Field offset: 0x0
			public const int ScoreFieldNumber = 1; //Field offset: 0x0
			public const int SubscoreFieldNumber = 2; //Field offset: 0x0
			public const int MetadataFieldNumber = 3; //Field offset: 0x0
			public const int OperatorFieldNumber = 4; //Field offset: 0x0
			private UnknownFieldSet _unknownFields; //Field offset: 0x10
			private long score_; //Field offset: 0x18
			private long subscore_; //Field offset: 0x20
			private string metadata_; //Field offset: 0x28
			private Operator operator_; //Field offset: 0x30

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor
			{
				 get { } //Length: 204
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
			public Operator Operator
			{
				 get { } //Length: 8
				 set { } //Length: 8
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<LeaderboardRecordWrite> Parser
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

			private static LeaderboardRecordWrite() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LeaderboardRecordWrite() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LeaderboardRecordWrite(LeaderboardRecordWrite other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int CalculateSize() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override LeaderboardRecordWrite Clone() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(LeaderboardRecordWrite other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual bool Equals(object other) { }

			public static MessageDescriptor get_Descriptor() { }

			public string get_Metadata() { }

			public Operator get_Operator() { }

			public static MessageParser<LeaderboardRecordWrite> get_Parser() { }

			public long get_Score() { }

			public long get_Subscore() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual int GetHashCode() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override void MergeFrom(LeaderboardRecordWrite other) { }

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

			public void set_Metadata(string value) { }

			public void set_Operator(Operator value) { }

			public void set_Score(long value) { }

			public void set_Subscore(long value) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual string ToString() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override void WriteTo(CodedOutputStream output) { }

		}


	}

	private static readonly MessageParser<WriteLeaderboardRecordRequest> _parser; //Field offset: 0x0
	public const int LeaderboardIdFieldNumber = 1; //Field offset: 0x0
	public const int RecordFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string leaderboardId_; //Field offset: 0x18
	private LeaderboardRecordWrite record_; //Field offset: 0x20

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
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
	public static MessageParser<WriteLeaderboardRecordRequest> Parser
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
	public LeaderboardRecordWrite Record
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static WriteLeaderboardRecordRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WriteLeaderboardRecordRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WriteLeaderboardRecordRequest(WriteLeaderboardRecordRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override WriteLeaderboardRecordRequest Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(WriteLeaderboardRecordRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public string get_LeaderboardId() { }

	public static MessageParser<WriteLeaderboardRecordRequest> get_Parser() { }

	public LeaderboardRecordWrite get_Record() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(WriteLeaderboardRecordRequest other) { }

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

	public void set_LeaderboardId(string value) { }

	public void set_Record(LeaderboardRecordWrite value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

