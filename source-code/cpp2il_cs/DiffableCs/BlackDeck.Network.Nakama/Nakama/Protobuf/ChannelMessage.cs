namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ChannelMessage : IMessage<ChannelMessage>, IMessage, IEquatable<ChannelMessage>, IDeepCloneable<ChannelMessage>, IBufferMessage, IApiChannelMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ChannelMessage <.cctor>b__97_0() { }

	}

	private static readonly MessageParser<ChannelMessage> _parser; //Field offset: 0x0
	public const int PersistentFieldNumber = 9; //Field offset: 0x0
	public const int GroupIdFieldNumber = 11; //Field offset: 0x0
	public const int UpdateTimeFieldNumber = 8; //Field offset: 0x0
	public const int UserIdOneFieldNumber = 12; //Field offset: 0x0
	public const int CreateTimeFieldNumber = 7; //Field offset: 0x0
	public const int UserIdTwoFieldNumber = 13; //Field offset: 0x0
	public const int ContentFieldNumber = 6; //Field offset: 0x0
	public const int UsernameFieldNumber = 5; //Field offset: 0x0
	public const int RoomNameFieldNumber = 10; //Field offset: 0x0
	public const int CodeFieldNumber = 3; //Field offset: 0x0
	public const int MessageIdFieldNumber = 2; //Field offset: 0x0
	public const int ChannelIdFieldNumber = 1; //Field offset: 0x0
	public const int SenderIdFieldNumber = 4; //Field offset: 0x0
	private static readonly FieldCodec<Nullable`1<Int32>> _single_code_codec; //Field offset: 0x8
	private static readonly FieldCodec<Nullable`1<Boolean>> _single_persistent_codec; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string channelId_; //Field offset: 0x18
	private string messageId_; //Field offset: 0x20
	private Nullable<Int32> code_; //Field offset: 0x28
	private string senderId_; //Field offset: 0x30
	private string username_; //Field offset: 0x38
	private string content_; //Field offset: 0x40
	private Timestamp createTime_; //Field offset: 0x48
	private Timestamp updateTime_; //Field offset: 0x50
	private Nullable<Boolean> persistent_; //Field offset: 0x58
	private string roomName_; //Field offset: 0x60
	private string groupId_; //Field offset: 0x68
	private string userIdOne_; //Field offset: 0x70
	private string userIdTwo_; //Field offset: 0x78

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ChannelId
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Nullable<Int32> Code
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string Content
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp CreateTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string GroupId
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string MessageId
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	private override int Nakama.IApiChannelMessage.Code
	{
		private get { } //Length: 80
	}

	[Nullable(1)]
	private override string Nakama.IApiChannelMessage.CreateTime
	{
		[NullableContext(1)]
		private get { } //Length: 12
	}

	private override bool Nakama.IApiChannelMessage.Persistent
	{
		private get { } //Length: 68
	}

	[Nullable(1)]
	private override string Nakama.IApiChannelMessage.UpdateTime
	{
		[NullableContext(1)]
		private get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ChannelMessage> Parser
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
	public Nullable<Boolean> Persistent
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string RoomName
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string SenderId
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp UpdateTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string UserIdOne
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string UserIdTwo
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string Username
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	private static ChannelMessage() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChannelMessage() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChannelMessage(ChannelMessage other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override ChannelMessage Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(ChannelMessage other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public override string get_ChannelId() { }

	public Nullable<Int32> get_Code() { }

	public override string get_Content() { }

	public Timestamp get_CreateTime() { }

	public static MessageDescriptor get_Descriptor() { }

	public override string get_GroupId() { }

	public override string get_MessageId() { }

	public static MessageParser<ChannelMessage> get_Parser() { }

	public Nullable<Boolean> get_Persistent() { }

	public override string get_RoomName() { }

	public override string get_SenderId() { }

	public Timestamp get_UpdateTime() { }

	public override string get_UserIdOne() { }

	public override string get_UserIdTwo() { }

	public override string get_Username() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(ChannelMessage other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	private override int Nakama.IApiChannelMessage.get_Code() { }

	[NullableContext(1)]
	private override string Nakama.IApiChannelMessage.get_CreateTime() { }

	private override bool Nakama.IApiChannelMessage.get_Persistent() { }

	[NullableContext(1)]
	private override string Nakama.IApiChannelMessage.get_UpdateTime() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ChannelId(string value) { }

	public void set_Code(Nullable<Int32> value) { }

	public void set_Content(string value) { }

	public void set_CreateTime(Timestamp value) { }

	public void set_GroupId(string value) { }

	public void set_MessageId(string value) { }

	public void set_Persistent(Nullable<Boolean> value) { }

	public void set_RoomName(string value) { }

	public void set_SenderId(string value) { }

	public void set_UpdateTime(Timestamp value) { }

	public void set_UserIdOne(string value) { }

	public void set_UserIdTwo(string value) { }

	public void set_Username(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

