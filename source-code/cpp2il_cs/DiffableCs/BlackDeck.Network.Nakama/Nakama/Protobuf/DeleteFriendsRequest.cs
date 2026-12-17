namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class DeleteFriendsRequest : IMessage<DeleteFriendsRequest>, IMessage, IEquatable<DeleteFriendsRequest>, IDeepCloneable<DeleteFriendsRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DeleteFriendsRequest <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<DeleteFriendsRequest> _parser; //Field offset: 0x0
	public const int IdsFieldNumber = 1; //Field offset: 0x0
	public const int UsernamesFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<String> _repeated_ids_codec; //Field offset: 0x8
	private static readonly FieldCodec<String> _repeated_usernames_codec; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<String> ids_; //Field offset: 0x18
	private readonly RepeatedField<String> usernames_; //Field offset: 0x20

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<String> Ids
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DeleteFriendsRequest> Parser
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
	public RepeatedField<String> Usernames
	{
		 get { } //Length: 8
	}

	private static DeleteFriendsRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DeleteFriendsRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DeleteFriendsRequest(DeleteFriendsRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override DeleteFriendsRequest Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(DeleteFriendsRequest other) { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<String> get_Ids() { }

	public static MessageParser<DeleteFriendsRequest> get_Parser() { }

	public RepeatedField<String> get_Usernames() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(DeleteFriendsRequest other) { }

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

