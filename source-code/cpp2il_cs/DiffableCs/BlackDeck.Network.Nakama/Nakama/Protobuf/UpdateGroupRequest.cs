namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class UpdateGroupRequest : IMessage<UpdateGroupRequest>, IMessage, IEquatable<UpdateGroupRequest>, IDeepCloneable<UpdateGroupRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal UpdateGroupRequest <.cctor>b__57_0() { }

	}

	private static readonly MessageParser<UpdateGroupRequest> _parser; //Field offset: 0x0
	public const int GroupIdFieldNumber = 1; //Field offset: 0x0
	public const int NameFieldNumber = 2; //Field offset: 0x0
	public const int DescriptionFieldNumber = 3; //Field offset: 0x0
	public const int LangTagFieldNumber = 4; //Field offset: 0x0
	public const int OpenFieldNumber = 6; //Field offset: 0x0
	public const int AvatarUrlFieldNumber = 5; //Field offset: 0x0
	private static readonly FieldCodec<String> _single_name_codec; //Field offset: 0x8
	private static readonly FieldCodec<String> _single_description_codec; //Field offset: 0x10
	private static readonly FieldCodec<String> _single_langTag_codec; //Field offset: 0x18
	private static readonly FieldCodec<String> _single_avatarUrl_codec; //Field offset: 0x20
	private static readonly FieldCodec<Nullable`1<Boolean>> _single_open_codec; //Field offset: 0x28
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string groupId_; //Field offset: 0x18
	private string name_; //Field offset: 0x20
	private string description_; //Field offset: 0x28
	private string langTag_; //Field offset: 0x30
	private string avatarUrl_; //Field offset: 0x38
	private Nullable<Boolean> open_; //Field offset: 0x40

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string AvatarUrl
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Description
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
	public string GroupId
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string LangTag
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Name
	{
		 get { } //Length: 8
		 set { } //Length: 8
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
	public static MessageParser<UpdateGroupRequest> Parser
	{
		 get { } //Length: 88
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 76
	}

	private static UpdateGroupRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdateGroupRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdateGroupRequest(UpdateGroupRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override UpdateGroupRequest Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(UpdateGroupRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public string get_AvatarUrl() { }

	public string get_Description() { }

	public static MessageDescriptor get_Descriptor() { }

	public string get_GroupId() { }

	public string get_LangTag() { }

	public string get_Name() { }

	public Nullable<Boolean> get_Open() { }

	public static MessageParser<UpdateGroupRequest> get_Parser() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(UpdateGroupRequest other) { }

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

	public void set_GroupId(string value) { }

	public void set_LangTag(string value) { }

	public void set_Name(string value) { }

	public void set_Open(Nullable<Boolean> value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

