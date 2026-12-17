namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkGuildInfo
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<NetworkUserInfo, Boolean> <>9__48_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <get_OnlineCount>b__48_0(NetworkUserInfo infoUser) { }

	}

	[JsonProperty("Id")]
	private string id; //Field offset: 0x10
	[JsonProperty("Name")]
	private string name; //Field offset: 0x18
	[JsonProperty("Description")]
	private string description; //Field offset: 0x20
	[JsonProperty("AvatarUrl")]
	private string avatarUrl; //Field offset: 0x28
	[JsonProperty("Open")]
	private bool open; //Field offset: 0x30
	[JsonProperty("LangTag")]
	private string langTag; //Field offset: 0x38
	[JsonProperty("MaxCount")]
	private int maxCount; //Field offset: 0x40
	[JsonProperty("Power")]
	private long power; //Field offset: 0x48
	[JsonProperty("CreateTime")]
	private string createTime; //Field offset: 0x50
	[JsonProperty("Metadata")]
	private NetworkGuildMetadata metadata; //Field offset: 0x58
	[JsonProperty("Users")]
	private List<NetworkUserInfo> users; //Field offset: 0x60
	[JsonProperty("CallerUserState")]
	private NetworkGuildCallerUserState callerUserState; //Field offset: 0x68
	[JsonIgnore]
	private Nullable<Int32> _iconBack; //Field offset: 0x70
	[JsonIgnore]
	private Nullable<Int32> _iconFront; //Field offset: 0x78
	[JsonIgnore]
	private string _cleanName; //Field offset: 0x80
	private DateTime _createTime; //Field offset: 0x88
	[JsonIgnore]
	[Nullable(2)]
	private Version _versionData; //Field offset: 0x90

	[JsonIgnore]
	public string AvatarUrl
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public NetworkGuildCallerUserState CallerUserState
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public DateTime CreateTime
	{
		 get { } //Length: 236
	}

	[JsonIgnore]
	public string GuildShard
	{
		 get { } //Length: 28
	}

	[JsonIgnore]
	public int IconBack
	{
		 get { } //Length: 220
	}

	[JsonIgnore]
	public int IconFront
	{
		 get { } //Length: 224
	}

	[JsonIgnore]
	public string Id
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string LangTag
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int MaxCount
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public NetworkGuildMetadata Metadata
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string Name
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int OnlineCount
	{
		 get { } //Length: 252
	}

	[JsonIgnore]
	public bool Open
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public long Power
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public IReadOnlyList<NetworkUserInfo> Users
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string Version
	{
		 get { } //Length: 28
	}

	[JsonIgnore]
	public Version VersionData
	{
		 get { } //Length: 244
	}

	public NetworkGuildInfo(string id, string name, string avatarUrl) { }

	public NetworkGuildInfo(NetworkGuildInfo other) { }

	[JsonConstructor]
	public NetworkGuildInfo() { }

	public virtual bool Equals(object obj) { }

	public string get_AvatarUrl() { }

	public NetworkGuildCallerUserState get_CallerUserState() { }

	public DateTime get_CreateTime() { }

	public string get_GuildShard() { }

	public int get_IconBack() { }

	public int get_IconFront() { }

	public string get_Id() { }

	public string get_LangTag() { }

	public int get_MaxCount() { }

	public NetworkGuildMetadata get_Metadata() { }

	public string get_Name() { }

	public int get_OnlineCount() { }

	public bool get_Open() { }

	public long get_Power() { }

	public IReadOnlyList<NetworkUserInfo> get_Users() { }

	public string get_Version() { }

	public Version get_VersionData() { }

	public string GetCleanDescription() { }

	public string GetCleanName(int maxSymbols = -1) { }

	public int GetCurrentGuildExp(IConfigGuildLevel configGuildLevel) { }

	public int GetGuildLevel(IConfigGuildLevel configGuildLevel) { }

	public void UpdateGuildInfo(NetworkGuildInfo other, GuildChangeStatsType statsType, string source) { }

}

