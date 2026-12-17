namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class Account : IMessage<Account>, IMessage, IEquatable<Account>, IDeepCloneable<Account>, IBufferMessage, IApiAccount
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal Account <.cctor>b__65_0() { }

	}

	private static readonly MessageParser<Account> _parser; //Field offset: 0x0
	public const int VerifyTimeFieldNumber = 6; //Field offset: 0x0
	public const int CustomIdFieldNumber = 5; //Field offset: 0x0
	public const int DisableTimeFieldNumber = 7; //Field offset: 0x0
	public const int EmailFieldNumber = 3; //Field offset: 0x0
	public const int DevicesFieldNumber = 4; //Field offset: 0x0
	public const int WalletFieldNumber = 2; //Field offset: 0x0
	public const int UserFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<AccountDevice> _repeated_devices_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private User user_; //Field offset: 0x18
	private string wallet_; //Field offset: 0x20
	private string email_; //Field offset: 0x28
	private readonly RepeatedField<AccountDevice> devices_; //Field offset: 0x30
	private string customId_; //Field offset: 0x38
	private Timestamp verifyTime_; //Field offset: 0x40
	private Timestamp disableTime_; //Field offset: 0x48

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string CustomId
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
	public RepeatedField<AccountDevice> Devices
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp DisableTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string Email
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[Nullable(1)]
	private override IEnumerable<IApiAccountDevice> Nakama.IApiAccount.Devices
	{
		[NullableContext(1)]
		private get { } //Length: 8
	}

	[Nullable(2)]
	private override string Nakama.IApiAccount.DisableTime
	{
		[NullableContext(2)]
		private get { } //Length: 128
	}

	[Nullable(1)]
	private override IApiUser Nakama.IApiAccount.User
	{
		[NullableContext(1)]
		private get { } //Length: 8
	}

	[Nullable(2)]
	private override string Nakama.IApiAccount.VerifyTime
	{
		[NullableContext(2)]
		private get { } //Length: 128
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Account> Parser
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
	public User User
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp VerifyTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string Wallet
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	private static Account() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Account() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Account(Account other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override Account Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(Account other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public override string get_CustomId() { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<AccountDevice> get_Devices() { }

	public Timestamp get_DisableTime() { }

	public override string get_Email() { }

	public static MessageParser<Account> get_Parser() { }

	public User get_User() { }

	public Timestamp get_VerifyTime() { }

	public override string get_Wallet() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(Account other) { }

	[NullableContext(1)]
	private override IEnumerable<IApiAccountDevice> Nakama.IApiAccount.get_Devices() { }

	[NullableContext(2)]
	private override string Nakama.IApiAccount.get_DisableTime() { }

	[NullableContext(1)]
	private override IApiUser Nakama.IApiAccount.get_User() { }

	[NullableContext(2)]
	private override string Nakama.IApiAccount.get_VerifyTime() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_CustomId(string value) { }

	public void set_DisableTime(Timestamp value) { }

	public void set_Email(string value) { }

	public void set_User(User value) { }

	public void set_VerifyTime(Timestamp value) { }

	public void set_Wallet(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

