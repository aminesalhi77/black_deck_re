namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class Notification : IMessage<Notification>, IMessage, IEquatable<Notification>, IDeepCloneable<Notification>, IBufferMessage, IApiNotification
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal Notification <.cctor>b__59_0() { }

	}

	private static readonly MessageParser<Notification> _parser; //Field offset: 0x0
	public const int IdFieldNumber = 1; //Field offset: 0x0
	public const int SubjectFieldNumber = 2; //Field offset: 0x0
	public const int ContentFieldNumber = 3; //Field offset: 0x0
	public const int CodeFieldNumber = 4; //Field offset: 0x0
	public const int SenderIdFieldNumber = 5; //Field offset: 0x0
	public const int CreateTimeFieldNumber = 6; //Field offset: 0x0
	public const int PersistentFieldNumber = 7; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string id_; //Field offset: 0x18
	private string subject_; //Field offset: 0x20
	private string content_; //Field offset: 0x28
	private int code_; //Field offset: 0x30
	private string senderId_; //Field offset: 0x38
	private Timestamp createTime_; //Field offset: 0x40
	private bool persistent_; //Field offset: 0x48

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int Code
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
	public override string Id
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[Nullable(1)]
	private override string Nakama.IApiNotification.CreateTime
	{
		[NullableContext(1)]
		private get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Notification> Parser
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
	public override bool Persistent
	{
		 get { } //Length: 8
		 set { } //Length: 12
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
	public override string Subject
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	private static Notification() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Notification() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Notification(Notification other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override Notification Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(Notification other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public override int get_Code() { }

	public override string get_Content() { }

	public Timestamp get_CreateTime() { }

	public static MessageDescriptor get_Descriptor() { }

	public override string get_Id() { }

	public static MessageParser<Notification> get_Parser() { }

	public override bool get_Persistent() { }

	public override string get_SenderId() { }

	public override string get_Subject() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(Notification other) { }

	[NullableContext(1)]
	private override string Nakama.IApiNotification.get_CreateTime() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Code(int value) { }

	public void set_Content(string value) { }

	public void set_CreateTime(Timestamp value) { }

	public void set_Id(string value) { }

	public void set_Persistent(bool value) { }

	public void set_SenderId(string value) { }

	public void set_Subject(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

