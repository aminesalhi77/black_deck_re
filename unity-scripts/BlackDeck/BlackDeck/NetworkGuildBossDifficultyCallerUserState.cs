using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkGuildBossDifficultyCallerUserState
{
	[JsonProperty("UserDamage")]
	private long userDamage;

	[JsonIgnore]
	public long UserDamage => 0L;

	[JsonConstructor]
	public NetworkGuildBossDifficultyCallerUserState()
	{
	}

	public NetworkGuildBossDifficultyCallerUserState(long userDamage)
	{
	}

	public void SetUserDamage(long damage)
	{
	}
}
