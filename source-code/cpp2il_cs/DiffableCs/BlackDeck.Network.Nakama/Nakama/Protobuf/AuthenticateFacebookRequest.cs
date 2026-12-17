namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class AuthenticateFacebookRequest : IMessage<AuthenticateFacebookRequest>, IMessage, IEquatable<AuthenticateFacebookRequest>, IDeepCloneable<AuthenticateFacebookRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AuthenticateFacebookRequest <.cctor>b__44_0() { }

	}

	private static readonly MessageParser<AuthenticateFacebookRequest> _parser; //Field offset: 0x0
	public const int AccountFieldNumber = 1; //Field offset: 0x0
	public const int CreateFieldNumber = 2; //Field offset: 0x0
	public const int UsernameFieldNumber = 3; //Field offset: 0x0
	public const int SyncFieldNumber = 4; //Field offset: 0x0
	private static readonly FieldCodec<Nullable`1<Boolean>> _single_create_codec; //Field offset: 0x8
	private static readonly FieldCodec<Nullable`1<Boolean>> _single_sync_codec; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private AccountFacebook account_; //Field offset: 0x18
	private Nullable<Boolean> create_; //Field offset: 0x20
	private string username_; //Field offset: 0x28
	private Nullable<Boolean> sync_; //Field offset: 0x30

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AccountFacebook Account
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Nullable<Boolean> Create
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
	public static MessageParser<AuthenticateFacebookRequest> Parser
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
	public Nullable<Boolean> Sync
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Username
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	private static AuthenticateFacebookRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AuthenticateFacebookRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AuthenticateFacebookRequest(AuthenticateFacebookRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override AuthenticateFacebookRequest Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(AuthenticateFacebookRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public AccountFacebook get_Account() { }

	public Nullable<Boolean> get_Create() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<AuthenticateFacebookRequest> get_Parser() { }

	public Nullable<Boolean> get_Sync() { }

	public string get_Username() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(AuthenticateFacebookRequest other) { }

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

	public void set_Create(Nullable<Boolean> value) { }

	public void set_Sync(Nullable<Boolean> value) { }

	public void set_Username(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

