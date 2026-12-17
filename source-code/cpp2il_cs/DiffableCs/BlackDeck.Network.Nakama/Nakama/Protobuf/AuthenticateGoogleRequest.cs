namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class AuthenticateGoogleRequest : IMessage<AuthenticateGoogleRequest>, IMessage, IEquatable<AuthenticateGoogleRequest>, IDeepCloneable<AuthenticateGoogleRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AuthenticateGoogleRequest <.cctor>b__38_0() { }

	}

	private static readonly MessageParser<AuthenticateGoogleRequest> _parser; //Field offset: 0x0
	public const int AccountFieldNumber = 1; //Field offset: 0x0
	public const int CreateFieldNumber = 2; //Field offset: 0x0
	public const int UsernameFieldNumber = 3; //Field offset: 0x0
	private static readonly FieldCodec<Nullable`1<Boolean>> _single_create_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private AccountGoogle account_; //Field offset: 0x18
	private Nullable<Boolean> create_; //Field offset: 0x20
	private string username_; //Field offset: 0x28

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AccountGoogle Account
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
	public static MessageParser<AuthenticateGoogleRequest> Parser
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

	private static AuthenticateGoogleRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AuthenticateGoogleRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AuthenticateGoogleRequest(AuthenticateGoogleRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override AuthenticateGoogleRequest Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(AuthenticateGoogleRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public AccountGoogle get_Account() { }

	public Nullable<Boolean> get_Create() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<AuthenticateGoogleRequest> get_Parser() { }

	public string get_Username() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(AuthenticateGoogleRequest other) { }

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

	public void set_Account(AccountGoogle value) { }

	public void set_Create(Nullable<Boolean> value) { }

	public void set_Username(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

