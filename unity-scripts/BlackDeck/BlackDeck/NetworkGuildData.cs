using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkGuildData
{
	[JsonProperty("FragmentHelpDonate")]
	private List<NetworkGuildFragmentsDonationInfo> fragmentHelpDonates;

	[JsonProperty("GuildInfo")]
	private NetworkGuildInfo guildInfo;

	[JsonProperty("JoinRequestCount")]
	private int joinRequestCount;

	[JsonProperty("BansCount")]
	private int bansCount;

	[JsonIgnore]
	public List<NetworkGuildFragmentsDonationInfo> FragmentHelpDonates => null;

	[JsonIgnore]
	public NetworkGuildInfo GuildInfo => null;

	[JsonIgnore]
	public int JoinRequestCount => 0;

	[JsonIgnore]
	public int BansCount => 0;

	[JsonConstructor]
	public NetworkGuildData()
	{
	}
}
