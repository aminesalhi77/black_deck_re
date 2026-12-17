namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class CreateGroupRequest : IMessage<CreateGroupRequest>, IMessage, IEquatable<CreateGroupRequest>, IDeepCloneable<CreateGroupRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal CreateGroupRequest <.cctor>b__52_0() { }

	}

	private static readonly MessageParser<CreateGroupRequest> _parser; //Field offset: 0x0
	public const int NameFieldNumber = 1; //Field offset: 0x0
	public const int DescriptionFieldNumber = 2; //Field offset: 0x0
	public const int LangTagFieldNumber = 3; //Field offset: 0x0
	public const int AvatarUrlFieldNumber = 4; //Field offset: 0x0
	public const int OpenFieldNumber = 5; //Field offset: 0x0
	public const int MaxCountFieldNumber = 6; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string name_; //Field offset: 0x18
	private string description_; //Field offset: 0x20
	private string langTag_; //Field offset: 0x28
	private string avatarUrl_; //Field offset: 0x30
	private bool open_; //Field offset: 0x38
	private int maxCount_; //Field offset: 0x3C

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string AvatarUrl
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
	public string Name
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Open
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CreateGroupRequest> Parser
	{
		 get { } //Length: 88
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 76
	}

	private static CreateGroupRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CreateGroupRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CreateGroupRequest(CreateGroupRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override CreateGroupRequest Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(CreateGroupRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public string get_AvatarUrl() { }

	public string get_Description() { }

	public static MessageDescriptor get_Descriptor() { }

	public string get_LangTag() { }

	public int get_MaxCount() { }

	public string get_Name() { }

	public bool get_Open() { }

	public static MessageParser<CreateGroupRequest> get_Parser() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CreateGroupRequest other) { }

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

	public void set_AvatarUrl(string value) { }

	public void set_Description(string value) { }

	public void set_LangTag(string value) { }

	public void set_MaxCount(int value) { }

	public void set_Name(string value) { }

	public void set_Open(bool value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

