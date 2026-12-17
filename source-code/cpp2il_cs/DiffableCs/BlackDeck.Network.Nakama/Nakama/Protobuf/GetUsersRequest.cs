namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class GetUsersRequest : IMessage<GetUsersRequest>, IMessage, IEquatable<GetUsersRequest>, IDeepCloneable<GetUsersRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GetUsersRequest <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<GetUsersRequest> _parser; //Field offset: 0x0
	public const int IdsFieldNumber = 1; //Field offset: 0x0
	public const int UsernamesFieldNumber = 2; //Field offset: 0x0
	public const int FacebookIdsFieldNumber = 3; //Field offset: 0x0
	private static readonly FieldCodec<String> _repeated_ids_codec; //Field offset: 0x8
	private static readonly FieldCodec<String> _repeated_usernames_codec; //Field offset: 0x10
	private static readonly FieldCodec<String> _repeated_facebookIds_codec; //Field offset: 0x18
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<String> ids_; //Field offset: 0x18
	private readonly RepeatedField<String> usernames_; //Field offset: 0x20
	private readonly RepeatedField<String> facebookIds_; //Field offset: 0x28

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<String> FacebookIds
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<String> Ids
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GetUsersRequest> Parser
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

	private static GetUsersRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GetUsersRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GetUsersRequest(GetUsersRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override GetUsersRequest Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(GetUsersRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<String> get_FacebookIds() { }

	public RepeatedField<String> get_Ids() { }

	public static MessageParser<GetUsersRequest> get_Parser() { }

	public RepeatedField<String> get_Usernames() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(GetUsersRequest other) { }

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

