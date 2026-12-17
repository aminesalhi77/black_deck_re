namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class UpdateAccountRequest : IMessage<UpdateAccountRequest>, IMessage, IEquatable<UpdateAccountRequest>, IDeepCloneable<UpdateAccountRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal UpdateAccountRequest <.cctor>b__58_0() { }

	}

	private static readonly MessageParser<UpdateAccountRequest> _parser; //Field offset: 0x0
	public const int TimezoneFieldNumber = 6; //Field offset: 0x0
	public const int UsernameFieldNumber = 1; //Field offset: 0x0
	public const int LocationFieldNumber = 5; //Field offset: 0x0
	public const int DisplayNameFieldNumber = 2; //Field offset: 0x0
	public const int LangTagFieldNumber = 4; //Field offset: 0x0
	public const int AvatarUrlFieldNumber = 3; //Field offset: 0x0
	private static readonly FieldCodec<String> _single_username_codec; //Field offset: 0x8
	private static readonly FieldCodec<String> _single_displayName_codec; //Field offset: 0x10
	private static readonly FieldCodec<String> _single_avatarUrl_codec; //Field offset: 0x18
	private static readonly FieldCodec<String> _single_langTag_codec; //Field offset: 0x20
	private static readonly FieldCodec<String> _single_location_codec; //Field offset: 0x28
	private static readonly FieldCodec<String> _single_timezone_codec; //Field offset: 0x30
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string username_; //Field offset: 0x18
	private string displayName_; //Field offset: 0x20
	private string avatarUrl_; //Field offset: 0x28
	private string langTag_; //Field offset: 0x30
	private string location_; //Field offset: 0x38
	private string timezone_; //Field offset: 0x40

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string AvatarUrl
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
	public string DisplayName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string LangTag
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Location
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<UpdateAccountRequest> Parser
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
	public string Timezone
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Username
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static UpdateAccountRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdateAccountRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdateAccountRequest(UpdateAccountRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override UpdateAccountRequest Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(UpdateAccountRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public string get_AvatarUrl() { }

	public static MessageDescriptor get_Descriptor() { }

	public string get_DisplayName() { }

	public string get_LangTag() { }

	public string get_Location() { }

	public static MessageParser<UpdateAccountRequest> get_Parser() { }

	public string get_Timezone() { }

	public string get_Username() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(UpdateAccountRequest other) { }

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

	public void set_AvatarUrl(string value) { }

	public void set_DisplayName(string value) { }

	public void set_LangTag(string value) { }

	public void set_Location(string value) { }

	public void set_Timezone(string value) { }

	public void set_Username(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

