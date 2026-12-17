namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ChannelMessageList : IMessage<ChannelMessageList>, IMessage, IEquatable<ChannelMessageList>, IDeepCloneable<ChannelMessageList>, IBufferMessage, IApiChannelMessageList
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ChannelMessageList <.cctor>b__44_0() { }

	}

	private static readonly MessageParser<ChannelMessageList> _parser; //Field offset: 0x0
	public const int MessagesFieldNumber = 1; //Field offset: 0x0
	public const int NextCursorFieldNumber = 2; //Field offset: 0x0
	public const int PrevCursorFieldNumber = 3; //Field offset: 0x0
	public const int CacheableCursorFieldNumber = 4; //Field offset: 0x0
	private static readonly FieldCodec<ChannelMessage> _repeated_messages_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<ChannelMessage> messages_; //Field offset: 0x18
	private string nextCursor_; //Field offset: 0x20
	private string prevCursor_; //Field offset: 0x28
	private string cacheableCursor_; //Field offset: 0x30

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string CacheableCursor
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
	public RepeatedField<ChannelMessage> Messages
	{
		 get { } //Length: 8
	}

	[Nullable(1)]
	private override IEnumerable<IApiChannelMessage> Nakama.IApiChannelMessageList.Messages
	{
		[NullableContext(1)]
		private get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string NextCursor
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ChannelMessageList> Parser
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
	public override string PrevCursor
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	private static ChannelMessageList() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChannelMessageList() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChannelMessageList(ChannelMessageList other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override ChannelMessageList Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(ChannelMessageList other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public override string get_CacheableCursor() { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<ChannelMessage> get_Messages() { }

	public override string get_NextCursor() { }

	public static MessageParser<ChannelMessageList> get_Parser() { }

	public override string get_PrevCursor() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(ChannelMessageList other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	[NullableContext(1)]
	private override IEnumerable<IApiChannelMessage> Nakama.IApiChannelMessageList.get_Messages() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_CacheableCursor(string value) { }

	public void set_NextCursor(string value) { }

	public void set_PrevCursor(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

