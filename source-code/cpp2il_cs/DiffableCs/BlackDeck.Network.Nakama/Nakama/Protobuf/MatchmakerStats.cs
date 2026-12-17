namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class MatchmakerStats : IMessage<MatchmakerStats>, IMessage, IEquatable<MatchmakerStats>, IDeepCloneable<MatchmakerStats>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal MatchmakerStats <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<MatchmakerStats> _parser; //Field offset: 0x0
	public const int TicketCountFieldNumber = 1; //Field offset: 0x0
	public const int OldestTicketCreateTimeFieldNumber = 2; //Field offset: 0x0
	public const int CompletionsFieldNumber = 3; //Field offset: 0x0
	private static readonly FieldCodec<MatchmakerCompletionStats> _repeated_completions_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private int ticketCount_; //Field offset: 0x18
	private Timestamp oldestTicketCreateTime_; //Field offset: 0x20
	private readonly RepeatedField<MatchmakerCompletionStats> completions_; //Field offset: 0x28

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MatchmakerCompletionStats> Completions
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp OldestTicketCreateTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MatchmakerStats> Parser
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
	public int TicketCount
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static MatchmakerStats() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchmakerStats() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchmakerStats(MatchmakerStats other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override MatchmakerStats Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(MatchmakerStats other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public RepeatedField<MatchmakerCompletionStats> get_Completions() { }

	public static MessageDescriptor get_Descriptor() { }

	public Timestamp get_OldestTicketCreateTime() { }

	public static MessageParser<MatchmakerStats> get_Parser() { }

	public int get_TicketCount() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(MatchmakerStats other) { }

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

	public void set_OldestTicketCreateTime(Timestamp value) { }

	public void set_TicketCount(int value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

