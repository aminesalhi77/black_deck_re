namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class DeleteLeaderboardRecordRequest : IMessage<DeleteLeaderboardRecordRequest>, IMessage, IEquatable<DeleteLeaderboardRecordRequest>, IDeepCloneable<DeleteLeaderboardRecordRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DeleteLeaderboardRecordRequest <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<DeleteLeaderboardRecordRequest> _parser; //Field offset: 0x0
	public const int LeaderboardIdFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string leaderboardId_; //Field offset: 0x18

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
	public static MessageParser<DeleteLeaderboardRecordRequest> Parser
	{
		 get { } //Length: 88
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 76
	}

	private static DeleteLeaderboardRecordRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DeleteLeaderboardRecordRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DeleteLeaderboardRecordRequest(DeleteLeaderboardRecordRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override DeleteLeaderboardRecordRequest Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(DeleteLeaderboardRecordRequest other) { }

	public static MessageDescriptor get_Descriptor() { }

	public string get_LeaderboardId() { }

	public static MessageParser<DeleteLeaderboardRecordRequest> get_Parser() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(DeleteLeaderboardRecordRequest other) { }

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

