namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ListTournamentRecordsRequest : IMessage<ListTournamentRecordsRequest>, IMessage, IEquatable<ListTournamentRecordsRequest>, IDeepCloneable<ListTournamentRecordsRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ListTournamentRecordsRequest <.cctor>b__49_0() { }

	}

	private static readonly MessageParser<ListTournamentRecordsRequest> _parser; //Field offset: 0x0
	public const int TournamentIdFieldNumber = 1; //Field offset: 0x0
	public const int OwnerIdsFieldNumber = 2; //Field offset: 0x0
	public const int LimitFieldNumber = 3; //Field offset: 0x0
	public const int CursorFieldNumber = 4; //Field offset: 0x0
	public const int ExpiryFieldNumber = 5; //Field offset: 0x0
	private static readonly FieldCodec<String> _repeated_ownerIds_codec; //Field offset: 0x8
	private static readonly FieldCodec<Nullable`1<Int32>> _single_limit_codec; //Field offset: 0x10
	private static readonly FieldCodec<Nullable`1<Int64>> _single_expiry_codec; //Field offset: 0x18
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string tournamentId_; //Field offset: 0x18
	private readonly RepeatedField<String> ownerIds_; //Field offset: 0x20
	private Nullable<Int32> limit_; //Field offset: 0x28
	private string cursor_; //Field offset: 0x30
	private Nullable<Int64> expiry_; //Field offset: 0x38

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
	public Nullable<Int32> Limit
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<String> OwnerIds
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ListTournamentRecordsRequest> Parser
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

	private static ListTournamentRecordsRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ListTournamentRecordsRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ListTournamentRecordsRequest(ListTournamentRecordsRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override ListTournamentRecordsRequest Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(ListTournamentRecordsRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public string get_Cursor() { }

	public static MessageDescriptor get_Descriptor() { }

	public Nullable<Int64> get_Expiry() { }

	public Nullable<Int32> get_Limit() { }

	public RepeatedField<String> get_OwnerIds() { }

	public static MessageParser<ListTournamentRecordsRequest> get_Parser() { }

	public string get_TournamentId() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(ListTournamentRecordsRequest other) { }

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

	public void set_Limit(Nullable<Int32> value) { }

	public void set_TournamentId(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

