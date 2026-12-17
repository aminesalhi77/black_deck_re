using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkGuildInfo
{
	[JsonProperty("Id")]
	private string id;

	[JsonProperty("Name")]
	private string name;

	[JsonProperty("Description")]
	private string description;

	[JsonProperty("AvatarUrl")]
	private string avatarUrl;

	[JsonProperty("Open")]
	private bool open;

	[JsonProperty("LangTag")]
	private string langTag;

	[JsonProperty("MaxCount")]
	private int maxCount;

	[JsonProperty("Power")]
	private long power;

	[JsonProperty("CreateTime")]
	private string createTime;

	[JsonProperty("Metadata")]
	private NetworkGuildMetadata metadata;

	[JsonProperty("Users")]
	private List<NetworkUserInfo> users;

	[JsonProperty("CallerUserState")]
	private NetworkGuildCallerUserState callerUserState;

	[JsonIgnore]
	private int? _iconBack;

	[JsonIgnore]
	private int? _iconFront;

	[JsonIgnore]
	private string _cleanName;

	private DateTime _createTime;

	[JsonIgnore]
	private Version? _versionData;

	[JsonIgnore]
	public string Id => null;

	[JsonIgnore]
	public string Name => null;

	[JsonIgnore]
	public string AvatarUrl => null;

	[JsonIgnore]
	public bool Open => false;

	[JsonIgnore]
	public string LangTag => null;

	[JsonIgnore]
	public int MaxCount => 0;

	[JsonIgnore]
	public long Power => 0L;

	[JsonIgnore]
	public DateTime CreateTime => default;

	[JsonIgnore]
	public NetworkGuildMetadata Metadata => null;

	[JsonIgnore]
	public IReadOnlyList<NetworkUserInfo> Users => null;

	[JsonIgnore]
	public NetworkGuildCallerUserState CallerUserState => null;

	[JsonIgnore]
	public string GuildShard => null;

	[JsonIgnore]
	public string Version => null;

	[JsonIgnore]
	public Version VersionData => null;

	[JsonIgnore]
	public int IconBack => 0;

	[JsonIgnore]
	public int IconFront => 0;

	[JsonIgnore]
	public int OnlineCount => 0;

	[JsonConstructor]
	public NetworkGuildInfo()
	{
	}

	public NetworkGuildInfo(string id, string name, string avatarUrl)
	{
	}

	public NetworkGuildInfo(NetworkGuildInfo other)
	{
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public void UpdateGuildInfo(NetworkGuildInfo other, GuildChangeStatsType statsType, string source)
	{
	}

	public string GetCleanName(int maxSymbols = -1)
	{
		return null;
	}

	public string GetCleanDescription()
	{
		return null;
	}

	public int GetGuildLevel(IConfigGuildLevel configGuildLevel)
	{
		return 0;
	}

	public int GetCurrentGuildExp(IConfigGuildLevel configGuildLevel)
	{
		return 0;
	}
}
