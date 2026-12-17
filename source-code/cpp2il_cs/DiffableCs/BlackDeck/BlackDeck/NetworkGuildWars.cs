namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkGuildWars
{
	[JsonProperty("wars")]
	private List<NetworkGuildWarInfo> wars; //Field offset: 0x10
	[JsonProperty("actions")]
	private List<NetworkGuildWarAction> actions; //Field offset: 0x18
	[JsonProperty("champions")]
	private List<NetworkGuildWarChampion> champions; //Field offset: 0x20
	[JsonProperty("guilds_info")]
	private List<NetworkGuildInfo> guildsInfo; //Field offset: 0x28

	[JsonIgnore]
	public List<NetworkGuildWarAction> Actions
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public List<NetworkGuildWarChampion> Champions
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public List<NetworkGuildInfo> GuildsInfo
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public List<NetworkGuildWarInfo> Wars
	{
		 get { } //Length: 8
	}

	public NetworkGuildWars() { }

	public List<NetworkGuildWarAction> get_Actions() { }

	public List<NetworkGuildWarChampion> get_Champions() { }

	public List<NetworkGuildInfo> get_GuildsInfo() { }

	public List<NetworkGuildWarInfo> get_Wars() { }

}

