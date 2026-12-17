namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class DeleteTournamentRecordRequest : IMessage<DeleteTournamentRecordRequest>, IMessage, IEquatable<DeleteTournamentRecordRequest>, IDeepCloneable<DeleteTournamentRecordRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DeleteTournamentRecordRequest <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<DeleteTournamentRecordRequest> _parser; //Field offset: 0x0
	public const int TournamentIdFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string tournamentId_; //Field offset: 0x18

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DeleteTournamentRecordRequest> Parser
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
	public string TournamentId
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	private static DeleteTournamentRecordRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DeleteTournamentRecordRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DeleteTournamentRecordRequest(DeleteTournamentRecordRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override DeleteTournamentRecordRequest Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(DeleteTournamentRecordRequest other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<DeleteTournamentRecordRequest> get_Parser() { }

	public string get_TournamentId() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(DeleteTournamentRecordRequest other) { }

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

	public void set_TournamentId(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

