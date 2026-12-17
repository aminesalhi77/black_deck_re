namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkGuildData
{
	[JsonProperty("FragmentHelpDonate")]
	private List<NetworkGuildFragmentsDonationInfo> fragmentHelpDonates; //Field offset: 0x10
	[JsonProperty("GuildInfo")]
	private NetworkGuildInfo guildInfo; //Field offset: 0x18
	[JsonProperty("JoinRequestCount")]
	private int joinRequestCount; //Field offset: 0x20
	[JsonProperty("BansCount")]
	private int bansCount; //Field offset: 0x24

	[JsonIgnore]
	public int BansCount
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public List<NetworkGuildFragmentsDonationInfo> FragmentHelpDonates
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public NetworkGuildInfo GuildInfo
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int JoinRequestCount
	{
		 get { } //Length: 8
	}

	[JsonConstructor]
	public NetworkGuildData() { }

	public int get_BansCount() { }

	public List<NetworkGuildFragmentsDonationInfo> get_FragmentHelpDonates() { }

	public NetworkGuildInfo get_GuildInfo() { }

	public int get_JoinRequestCount() { }

}

