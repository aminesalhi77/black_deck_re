namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ListUserGroupsRequest : IMessage<ListUserGroupsRequest>, IMessage, IEquatable<ListUserGroupsRequest>, IDeepCloneable<ListUserGroupsRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ListUserGroupsRequest <.cctor>b__44_0() { }

	}

	private static readonly MessageParser<ListUserGroupsRequest> _parser; //Field offset: 0x0
	public const int UserIdFieldNumber = 1; //Field offset: 0x0
	public const int LimitFieldNumber = 2; //Field offset: 0x0
	public const int StateFieldNumber = 3; //Field offset: 0x0
	public const int CursorFieldNumber = 4; //Field offset: 0x0
	private static readonly FieldCodec<Nullable`1<Int32>> _single_limit_codec; //Field offset: 0x8
	private static readonly FieldCodec<Nullable`1<Int32>> _single_state_codec; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string userId_; //Field offset: 0x18
	private Nullable<Int32> limit_; //Field offset: 0x20
	private Nullable<Int32> state_; //Field offset: 0x28
	private string cursor_; //Field offset: 0x30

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
	public Nullable<Int32> Limit
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ListUserGroupsRequest> Parser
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
	public Nullable<Int32> State
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string UserId
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	private static ListUserGroupsRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ListUserGroupsRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ListUserGroupsRequest(ListUserGroupsRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override ListUserGroupsRequest Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(ListUserGroupsRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public string get_Cursor() { }

	public static MessageDescriptor get_Descriptor() { }

	public Nullable<Int32> get_Limit() { }

	public static MessageParser<ListUserGroupsRequest> get_Parser() { }

	public Nullable<Int32> get_State() { }

	public string get_UserId() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(ListUserGroupsRequest other) { }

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

	public void set_Limit(Nullable<Int32> value) { }

	public void set_State(Nullable<Int32> value) { }

	public void set_UserId(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

