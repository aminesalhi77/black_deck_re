using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class UserFragmentsDonationInfo
{
	[JsonProperty("user_id")]
	private string userId;

	[JsonProperty("count")]
	private int count;

	[JsonIgnore]
	public string UserId => null;

	[JsonIgnore]
	public int Count => 0;

	[JsonConstructor]
	public UserFragmentsDonationInfo()
	{
	}

	public UserFragmentsDonationInfo(string userId, int count)
	{
	}
}
