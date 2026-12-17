namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class User : IMessage<User>, IMessage, IEquatable<User>, IDeepCloneable<User>, IBufferMessage, IApiUser
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal User <.cctor>b__116_0() { }

	}

	private static readonly MessageParser<User> _parser; //Field offset: 0x0
	public const int FacebookInstantGameIdFieldNumber = 17; //Field offset: 0x0
	public const int UpdateTimeFieldNumber = 16; //Field offset: 0x0
	public const int CreateTimeFieldNumber = 15; //Field offset: 0x0
	public const int EdgeCountFieldNumber = 14; //Field offset: 0x0
	public const int OnlineFieldNumber = 13; //Field offset: 0x0
	public const int SteamIdFieldNumber = 12; //Field offset: 0x0
	public const int GamecenterIdFieldNumber = 11; //Field offset: 0x0
	public const int GoogleIdFieldNumber = 10; //Field offset: 0x0
	public const int AppleIdFieldNumber = 18; //Field offset: 0x0
	public const int MetadataFieldNumber = 8; //Field offset: 0x0
	public const int TimezoneFieldNumber = 7; //Field offset: 0x0
	public const int FacebookIdFieldNumber = 9; //Field offset: 0x0
	public const int UsernameFieldNumber = 2; //Field offset: 0x0
	public const int LangTagFieldNumber = 5; //Field offset: 0x0
	public const int AvatarUrlFieldNumber = 4; //Field offset: 0x0
	public const int IdFieldNumber = 1; //Field offset: 0x0
	public const int LocationFieldNumber = 6; //Field offset: 0x0
	public const int DisplayNameFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string id_; //Field offset: 0x18
	private string username_; //Field offset: 0x20
	private string displayName_; //Field offset: 0x28
	private string avatarUrl_; //Field offset: 0x30
	private string langTag_; //Field offset: 0x38
	private string location_; //Field offset: 0x40
	private string timezone_; //Field offset: 0x48
	private string metadata_; //Field offset: 0x50
	private string facebookId_; //Field offset: 0x58
	private string googleId_; //Field offset: 0x60
	private string gamecenterId_; //Field offset: 0x68
	private string steamId_; //Field offset: 0x70
	private bool online_; //Field offset: 0x78
	private int edgeCount_; //Field offset: 0x7C
	private Timestamp createTime_; //Field offset: 0x80
	private Timestamp updateTime_; //Field offset: 0x88
	private string facebookInstantGameId_; //Field offset: 0x90
	private string appleId_; //Field offset: 0x98

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string AppleId
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string AvatarUrl
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp CreateTime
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
	public override string DisplayName
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int EdgeCount
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string FacebookId
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string FacebookInstantGameId
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string GamecenterId
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string GoogleId
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string Id
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string LangTag
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string Location
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string Metadata
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[Nullable(1)]
	private override string Nakama.IApiUser.CreateTime
	{
		[NullableContext(1)]
		private get { } //Length: 12
	}

	[Nullable(1)]
	private override string Nakama.IApiUser.UpdateTime
	{
		[NullableContext(1)]
		private get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Online
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<User> Parser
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
	public override string SteamId
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string Timezone
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp UpdateTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string Username
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	private static User() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public User() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public User(User other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override User Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(User other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public override string get_AppleId() { }

	public override string get_AvatarUrl() { }

	public Timestamp get_CreateTime() { }

	public static MessageDescriptor get_Descriptor() { }

	public override string get_DisplayName() { }

	public override int get_EdgeCount() { }

	public override string get_FacebookId() { }

	public override string get_FacebookInstantGameId() { }

	public override string get_GamecenterId() { }

	public override string get_GoogleId() { }

	public override string get_Id() { }

	public override string get_LangTag() { }

	public override string get_Location() { }

	public override string get_Metadata() { }

	public override bool get_Online() { }

	public static MessageParser<User> get_Parser() { }

	public override string get_SteamId() { }

	public override string get_Timezone() { }

	public Timestamp get_UpdateTime() { }

	public override string get_Username() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(User other) { }

	[NullableContext(1)]
	private override string Nakama.IApiUser.get_CreateTime() { }

	[NullableContext(1)]
	private override string Nakama.IApiUser.get_UpdateTime() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AppleId(string value) { }

	public void set_AvatarUrl(string value) { }

	public void set_CreateTime(Timestamp value) { }

	public void set_DisplayName(string value) { }

	public void set_EdgeCount(int value) { }

	public void set_FacebookId(string value) { }

	public void set_FacebookInstantGameId(string value) { }

	public void set_GamecenterId(string value) { }

	public void set_GoogleId(string value) { }

	public void set_Id(string value) { }

	public void set_LangTag(string value) { }

	public void set_Location(string value) { }

	public void set_Metadata(string value) { }

	public void set_Online(bool value) { }

	public void set_SteamId(string value) { }

	public void set_Timezone(string value) { }

	public void set_UpdateTime(Timestamp value) { }

	public void set_Username(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

