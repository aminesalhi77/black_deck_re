namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class DemoteGroupUsersRequest : IMessage<DemoteGroupUsersRequest>, IMessage, IEquatable<DemoteGroupUsersRequest>, IDeepCloneable<DemoteGroupUsersRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DemoteGroupUsersRequest <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<DemoteGroupUsersRequest> _parser; //Field offset: 0x0
	public const int GroupIdFieldNumber = 1; //Field offset: 0x0
	public const int UserIdsFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<String> _repeated_userIds_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string groupId_; //Field offset: 0x18
	private readonly RepeatedField<String> userIds_; //Field offset: 0x20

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
	public static MessageParser<DemoteGroupUsersRequest> Parser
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
	public RepeatedField<String> UserIds
	{
		 get { } //Length: 8
	}

	private static DemoteGroupUsersRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DemoteGroupUsersRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DemoteGroupUsersRequest(DemoteGroupUsersRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override DemoteGroupUsersRequest Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(DemoteGroupUsersRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public string get_GroupId() { }

	public static MessageParser<DemoteGroupUsersRequest> get_Parser() { }

	public RepeatedField<String> get_UserIds() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(DemoteGroupUsersRequest other) { }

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

	public void set_GroupId(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

