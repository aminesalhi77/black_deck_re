namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class AccountDevice : IMessage<AccountDevice>, IMessage, IEquatable<AccountDevice>, IDeepCloneable<AccountDevice>, IBufferMessage, IApiAccountDevice
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AccountDevice <.cctor>b__34_0() { }

	}

	private static readonly MessageParser<AccountDevice> _parser; //Field offset: 0x0
	public const int IdFieldNumber = 1; //Field offset: 0x0
	public const int VarsFieldNumber = 2; //Field offset: 0x0
	private static readonly Codec<String, String> _map_vars_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string id_; //Field offset: 0x18
	private readonly MapField<String, String> vars_; //Field offset: 0x20

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string Id
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[Nullable(1)]
	private override IDictionary<String, String> Nakama.IApiAccountDevice.Vars
	{
		[NullableContext(1)]
		private get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AccountDevice> Parser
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
	public MapField<String, String> Vars
	{
		 get { } //Length: 8
	}

	private static AccountDevice() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AccountDevice() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AccountDevice(AccountDevice other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override AccountDevice Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(AccountDevice other) { }

	public static MessageDescriptor get_Descriptor() { }

	public override string get_Id() { }

	public static MessageParser<AccountDevice> get_Parser() { }

	public MapField<String, String> get_Vars() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(AccountDevice other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	[NullableContext(1)]
	private override IDictionary<String, String> Nakama.IApiAccountDevice.get_Vars() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Id(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

