namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class NotificationList : IMessage<NotificationList>, IMessage, IEquatable<NotificationList>, IDeepCloneable<NotificationList>, IBufferMessage, IApiNotificationList
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal NotificationList <.cctor>b__34_0() { }

	}

	private static readonly MessageParser<NotificationList> _parser; //Field offset: 0x0
	public const int NotificationsFieldNumber = 1; //Field offset: 0x0
	public const int CacheableCursorFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<Notification> _repeated_notifications_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<Notification> notifications_; //Field offset: 0x18
	private string cacheableCursor_; //Field offset: 0x20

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

	[Nullable(1)]
	private override IEnumerable<IApiNotification> Nakama.IApiNotificationList.Notifications
	{
		[NullableContext(1)]
		private get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Notification> Notifications
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NotificationList> Parser
	{
		 get { } //Length: 88
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 76
	}

	private static NotificationList() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NotificationList() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NotificationList(NotificationList other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override NotificationList Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(NotificationList other) { }

	public override string get_CacheableCursor() { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<Notification> get_Notifications() { }

	public static MessageParser<NotificationList> get_Parser() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(NotificationList other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	[NullableContext(1)]
	private override IEnumerable<IApiNotification> Nakama.IApiNotificationList.get_Notifications() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_CacheableCursor(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

