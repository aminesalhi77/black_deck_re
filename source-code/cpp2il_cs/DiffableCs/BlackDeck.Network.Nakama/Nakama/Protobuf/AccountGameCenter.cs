namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class AccountGameCenter : IMessage<AccountGameCenter>, IMessage, IEquatable<AccountGameCenter>, IDeepCloneable<AccountGameCenter>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AccountGameCenter <.cctor>b__57_0() { }

	}

	private static readonly MessageParser<AccountGameCenter> _parser; //Field offset: 0x0
	public const int VarsFieldNumber = 7; //Field offset: 0x0
	public const int PublicKeyUrlFieldNumber = 6; //Field offset: 0x0
	public const int SignatureFieldNumber = 5; //Field offset: 0x0
	public const int TimestampSecondsFieldNumber = 3; //Field offset: 0x0
	public const int SaltFieldNumber = 4; //Field offset: 0x0
	public const int BundleIdFieldNumber = 2; //Field offset: 0x0
	public const int PlayerIdFieldNumber = 1; //Field offset: 0x0
	private static readonly Codec<String, String> _map_vars_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string playerId_; //Field offset: 0x18
	private string bundleId_; //Field offset: 0x20
	private long timestampSeconds_; //Field offset: 0x28
	private string salt_; //Field offset: 0x30
	private string signature_; //Field offset: 0x38
	private string publicKeyUrl_; //Field offset: 0x40
	private readonly MapField<String, String> vars_; //Field offset: 0x48

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string BundleId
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
	public static MessageParser<AccountGameCenter> Parser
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
	public string PlayerId
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string PublicKeyUrl
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Salt
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Signature
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TimestampSeconds
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<String, String> Vars
	{
		 get { } //Length: 8
	}

	private static AccountGameCenter() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AccountGameCenter() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AccountGameCenter(AccountGameCenter other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override AccountGameCenter Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(AccountGameCenter other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public string get_BundleId() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<AccountGameCenter> get_Parser() { }

	public string get_PlayerId() { }

	public string get_PublicKeyUrl() { }

	public string get_Salt() { }

	public string get_Signature() { }

	public long get_TimestampSeconds() { }

	public MapField<String, String> get_Vars() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(AccountGameCenter other) { }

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

	public void set_BundleId(string value) { }

	public void set_PlayerId(string value) { }

	public void set_PublicKeyUrl(string value) { }

	public void set_Salt(string value) { }

	public void set_Signature(string value) { }

	public void set_TimestampSeconds(long value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

