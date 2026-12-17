namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ListLeaderboardRecordsRequest : IMessage<ListLeaderboardRecordsRequest>, IMessage, IEquatable<ListLeaderboardRecordsRequest>, IDeepCloneable<ListLeaderboardRecordsRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ListLeaderboardRecordsRequest <.cctor>b__49_0() { }

	}

	private static readonly MessageParser<ListLeaderboardRecordsRequest> _parser; //Field offset: 0x0
	public const int LeaderboardIdFieldNumber = 1; //Field offset: 0x0
	public const int OwnerIdsFieldNumber = 2; //Field offset: 0x0
	public const int LimitFieldNumber = 3; //Field offset: 0x0
	public const int CursorFieldNumber = 4; //Field offset: 0x0
	public const int ExpiryFieldNumber = 5; //Field offset: 0x0
	private static readonly FieldCodec<String> _repeated_ownerIds_codec; //Field offset: 0x8
	private static readonly FieldCodec<Nullable`1<Int32>> _single_limit_codec; //Field offset: 0x10
	private static readonly FieldCodec<Nullable`1<Int64>> _single_expiry_codec; //Field offset: 0x18
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string leaderboardId_; //Field offset: 0x18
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
	public string LeaderboardId
	{
		 get { } //Length: 8
		 set { } //Length: 124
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
	public static MessageParser<ListLeaderboardRecordsRequest> Parser
	{
		 get { } //Length: 88
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 76
	}

	private static ListLeaderboardRecordsRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ListLeaderboardRecordsRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ListLeaderboardRecordsRequest(ListLeaderboardRecordsRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override ListLeaderboardRecordsRequest Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(ListLeaderboardRecordsRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public string get_Cursor() { }

	public static MessageDescriptor get_Descriptor() { }

	public Nullable<Int64> get_Expiry() { }

	public string get_LeaderboardId() { }

	public Nullable<Int32> get_Limit() { }

	public RepeatedField<String> get_OwnerIds() { }

	public static MessageParser<ListLeaderboardRecordsRequest> get_Parser() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(ListLeaderboardRecordsRequest other) { }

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

	public void set_LeaderboardId(string value) { }

	public void set_Limit(Nullable<Int32> value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

