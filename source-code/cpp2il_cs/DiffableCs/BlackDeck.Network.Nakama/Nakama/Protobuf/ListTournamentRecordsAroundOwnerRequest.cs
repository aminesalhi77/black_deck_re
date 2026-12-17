namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ListTournamentRecordsAroundOwnerRequest : IMessage<ListTournamentRecordsAroundOwnerRequest>, IMessage, IEquatable<ListTournamentRecordsAroundOwnerRequest>, IDeepCloneable<ListTournamentRecordsAroundOwnerRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ListTournamentRecordsAroundOwnerRequest <.cctor>b__49_0() { }

	}

	private static readonly MessageParser<ListTournamentRecordsAroundOwnerRequest> _parser; //Field offset: 0x0
	public const int TournamentIdFieldNumber = 1; //Field offset: 0x0
	public const int LimitFieldNumber = 2; //Field offset: 0x0
	public const int OwnerIdFieldNumber = 3; //Field offset: 0x0
	public const int ExpiryFieldNumber = 4; //Field offset: 0x0
	public const int CursorFieldNumber = 5; //Field offset: 0x0
	private static readonly FieldCodec<Nullable`1<UInt32>> _single_limit_codec; //Field offset: 0x8
	private static readonly FieldCodec<Nullable`1<Int64>> _single_expiry_codec; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string tournamentId_; //Field offset: 0x18
	private Nullable<UInt32> limit_; //Field offset: 0x20
	private string ownerId_; //Field offset: 0x28
	private Nullable<Int64> expiry_; //Field offset: 0x30
	private string cursor_; //Field offset: 0x40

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
	public Nullable<Int64> Expiry
	{
		 get { } //Length: 12
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Nullable<UInt32> Limit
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
	public static MessageParser<ListTournamentRecordsAroundOwnerRequest> Parser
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

	private static ListTournamentRecordsAroundOwnerRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ListTournamentRecordsAroundOwnerRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ListTournamentRecordsAroundOwnerRequest(ListTournamentRecordsAroundOwnerRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override ListTournamentRecordsAroundOwnerRequest Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(ListTournamentRecordsAroundOwnerRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public string get_Cursor() { }

	public static MessageDescriptor get_Descriptor() { }

	public Nullable<Int64> get_Expiry() { }

	public Nullable<UInt32> get_Limit() { }

	public string get_OwnerId() { }

	public static MessageParser<ListTournamentRecordsAroundOwnerRequest> get_Parser() { }

	public string get_TournamentId() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(ListTournamentRecordsAroundOwnerRequest other) { }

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

	public void set_Cursor(string value) { }

	public void set_Expiry(Nullable<Int64> value) { }

	public void set_Limit(Nullable<UInt32> value) { }

	public void set_OwnerId(string value) { }

	public void set_TournamentId(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

