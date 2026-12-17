namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class Group : IMessage<Group>, IMessage, IEquatable<Group>, IDeepCloneable<Group>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal Group <.cctor>b__83_0() { }

	}

	private static readonly MessageParser<Group> _parser; //Field offset: 0x0
	public const int OpenFieldNumber = 8; //Field offset: 0x0
	public const int CreateTimeFieldNumber = 11; //Field offset: 0x0
	public const int AvatarUrlFieldNumber = 7; //Field offset: 0x0
	public const int UpdateTimeFieldNumber = 12; //Field offset: 0x0
	public const int MetadataFieldNumber = 6; //Field offset: 0x0
	public const int LangTagFieldNumber = 5; //Field offset: 0x0
	public const int MaxCountFieldNumber = 10; //Field offset: 0x0
	public const int EdgeCountFieldNumber = 9; //Field offset: 0x0
	public const int NameFieldNumber = 3; //Field offset: 0x0
	public const int CreatorIdFieldNumber = 2; //Field offset: 0x0
	public const int IdFieldNumber = 1; //Field offset: 0x0
	public const int DescriptionFieldNumber = 4; //Field offset: 0x0
	private static readonly FieldCodec<Nullable`1<Boolean>> _single_open_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string id_; //Field offset: 0x18
	private string creatorId_; //Field offset: 0x20
	private string name_; //Field offset: 0x28
	private string description_; //Field offset: 0x30
	private string langTag_; //Field offset: 0x38
	private string metadata_; //Field offset: 0x40
	private string avatarUrl_; //Field offset: 0x48
	private Nullable<Boolean> open_; //Field offset: 0x50
	private int edgeCount_; //Field offset: 0x54
	private int maxCount_; //Field offset: 0x58
	private Timestamp createTime_; //Field offset: 0x60
	private Timestamp updateTime_; //Field offset: 0x68

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string AvatarUrl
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
	public string CreatorId
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Description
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
	public int EdgeCount
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Id
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string LangTag
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxCount
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Metadata
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Name
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Nullable<Boolean> Open
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Group> Parser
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
	public Timestamp UpdateTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static Group() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Group() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Group(Group other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override Group Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(Group other) { }

	public string get_AvatarUrl() { }

	public Timestamp get_CreateTime() { }

	public string get_CreatorId() { }

	public string get_Description() { }

	public static MessageDescriptor get_Descriptor() { }

	public int get_EdgeCount() { }

	public string get_Id() { }

	public string get_LangTag() { }

	public int get_MaxCount() { }

	public string get_Metadata() { }

	public string get_Name() { }

	public Nullable<Boolean> get_Open() { }

	public static MessageParser<Group> get_Parser() { }

	public Timestamp get_UpdateTime() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(Group other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AvatarUrl(string value) { }

	public void set_CreateTime(Timestamp value) { }

	public void set_CreatorId(string value) { }

	public void set_Description(string value) { }

	public void set_EdgeCount(int value) { }

	public void set_Id(string value) { }

	public void set_LangTag(string value) { }

	public void set_MaxCount(int value) { }

	public void set_Metadata(string value) { }

	public void set_Name(string value) { }

	public void set_Open(Nullable<Boolean> value) { }

	public void set_UpdateTime(Timestamp value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

