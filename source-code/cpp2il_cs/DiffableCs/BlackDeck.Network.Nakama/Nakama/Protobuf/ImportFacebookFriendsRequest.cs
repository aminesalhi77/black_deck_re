namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ImportFacebookFriendsRequest : IMessage<ImportFacebookFriendsRequest>, IMessage, IEquatable<ImportFacebookFriendsRequest>, IDeepCloneable<ImportFacebookFriendsRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ImportFacebookFriendsRequest <.cctor>b__33_0() { }

	}

	private static readonly MessageParser<ImportFacebookFriendsRequest> _parser; //Field offset: 0x0
	public const int AccountFieldNumber = 1; //Field offset: 0x0
	public const int ResetFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<Nullable`1<Boolean>> _single_reset_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private AccountFacebook account_; //Field offset: 0x18
	private Nullable<Boolean> reset_; //Field offset: 0x20

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AccountFacebook Account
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
	public static MessageParser<ImportFacebookFriendsRequest> Parser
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
	public Nullable<Boolean> Reset
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static ImportFacebookFriendsRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ImportFacebookFriendsRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ImportFacebookFriendsRequest(ImportFacebookFriendsRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override ImportFacebookFriendsRequest Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(ImportFacebookFriendsRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public AccountFacebook get_Account() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<ImportFacebookFriendsRequest> get_Parser() { }

	public Nullable<Boolean> get_Reset() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(ImportFacebookFriendsRequest other) { }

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

	public void set_Account(AccountFacebook value) { }

	public void set_Reset(Nullable<Boolean> value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

