namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class WriteTournamentRecordRequest : IMessage<WriteTournamentRecordRequest>, IMessage, IEquatable<WriteTournamentRecordRequest>, IDeepCloneable<WriteTournamentRecordRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal WriteTournamentRecordRequest <.cctor>b__33_0() { }

	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	internal static class Types
	{
		[DebuggerDisplay("{ToString(),nq}")]
		internal sealed class TournamentRecordWrite : IMessage<TournamentRecordWrite>, IMessage, IEquatable<TournamentRecordWrite>, IDeepCloneable<TournamentRecordWrite>, IBufferMessage
		{
			[CompilerGenerated]
			private sealed class <>c
			{
				public static readonly <>c <>9; //Field offset: 0x0

				private static <>c() { }

				public <>c() { }

				internal TournamentRecordWrite <.cctor>b__42_0() { }

			}

			private static readonly MessageParser<TournamentRecordWrite> _parser; //Field offset: 0x0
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
			public static MessageParser<TournamentRecordWrite> Parser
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

			private static TournamentRecordWrite() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public TournamentRecordWrite() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public TournamentRecordWrite(TournamentRecordWrite other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int CalculateSize() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override TournamentRecordWrite Clone() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(TournamentRecordWrite other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual bool Equals(object other) { }

			public static MessageDescriptor get_Descriptor() { }

			public string get_Metadata() { }

			public Operator get_Operator() { }

			public static MessageParser<TournamentRecordWrite> get_Parser() { }

			public long get_Score() { }

			public long get_Subscore() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual int GetHashCode() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override void MergeFrom(TournamentRecordWrite other) { }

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

	private static readonly MessageParser<WriteTournamentRecordRequest> _parser; //Field offset: 0x0
	public const int TournamentIdFieldNumber = 1; //Field offset: 0x0
	public const int RecordFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string tournamentId_; //Field offset: 0x18
	private TournamentRecordWrite record_; //Field offset: 0x20

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<WriteTournamentRecordRequest> Parser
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
	public TournamentRecordWrite Record
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string TournamentId
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	private static WriteTournamentRecordRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WriteTournamentRecordRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WriteTournamentRecordRequest(WriteTournamentRecordRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override WriteTournamentRecordRequest Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(WriteTournamentRecordRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<WriteTournamentRecordRequest> get_Parser() { }

	public TournamentRecordWrite get_Record() { }

	public string get_TournamentId() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(WriteTournamentRecordRequest other) { }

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

	public void set_Record(TournamentRecordWrite value) { }

	public void set_TournamentId(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

