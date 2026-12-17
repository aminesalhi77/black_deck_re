using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkGuildFragmentsDonationInfo
{
	[JsonProperty("UserId")]
	private string userId;

	[JsonProperty("UserName")]
	private string userName;

	[JsonProperty("Count")]
	private int count;

	[JsonIgnore]
	public string UserId => null;

	[JsonIgnore]
	public string UserName => null;

	[JsonIgnore]
	public int Count => 0;

	[JsonConstructor]
	public NetworkGuildFragmentsDonationInfo()
	{
	}
}
