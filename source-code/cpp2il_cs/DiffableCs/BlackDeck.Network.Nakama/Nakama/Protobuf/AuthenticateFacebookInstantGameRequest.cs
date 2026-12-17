namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class AuthenticateFacebookInstantGameRequest : IMessage<AuthenticateFacebookInstantGameRequest>, IMessage, IEquatable<AuthenticateFacebookInstantGameRequest>, IDeepCloneable<AuthenticateFacebookInstantGameRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AuthenticateFacebookInstantGameRequest <.cctor>b__38_0() { }

	}

	private static readonly MessageParser<AuthenticateFacebookInstantGameRequest> _parser; //Field offset: 0x0
	public const int AccountFieldNumber = 1; //Field offset: 0x0
	public const int CreateFieldNumber = 2; //Field offset: 0x0
	public const int UsernameFieldNumber = 3; //Field offset: 0x0
	private static readonly FieldCodec<Nullable`1<Boolean>> _single_create_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private AccountFacebookInstantGame account_; //Field offset: 0x18
	private Nullable<Boolean> create_; //Field offset: 0x20
	private string username_; //Field offset: 0x28

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AccountFacebookInstantGame Account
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
	public static MessageParser<AuthenticateFacebookInstantGameRequest> Parser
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
	public string Username
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	private static AuthenticateFacebookInstantGameRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AuthenticateFacebookInstantGameRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AuthenticateFacebookInstantGameRequest(AuthenticateFacebookInstantGameRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override AuthenticateFacebookInstantGameRequest Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(AuthenticateFacebookInstantGameRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public AccountFacebookInstantGame get_Account() { }

	public Nullable<Boolean> get_Create() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<AuthenticateFacebookInstantGameRequest> get_Parser() { }

	public string get_Username() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(AuthenticateFacebookInstantGameRequest other) { }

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

	public void set_Account(AccountFacebookInstantGame value) { }

	public void set_Create(Nullable<Boolean> value) { }

	public void set_Username(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

