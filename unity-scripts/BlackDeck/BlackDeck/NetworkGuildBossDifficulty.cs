using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkGuildBossDifficulty
{
	[JsonProperty("Difficulty")]
	private int difficulty;

	[JsonProperty("ReceivedDamage")]
	private long receivedDamage;

	[JsonProperty("UserAttackedCount")]
	private int userAttackedCount;

	[JsonProperty("UserAttackedLast")]
	private NetworkGuildBossDifficultyUserAttackedLast userAttackedLast;

	[JsonProperty("CallerUserState")]
	private NetworkGuildBossDifficultyCallerUserState callerUserState;

	[JsonIgnore]
	public ConfigEnums.GuildBossDifficulty Difficulty => ConfigEnums.GuildBossDifficulty.None;

	[JsonIgnore]
	public long ReceivedDamage => 0L;

	[JsonIgnore]
	public int UserAttackedCount => 0;

	[JsonIgnore]
	public NetworkGuildBossDifficultyUserAttackedLast UserAttackedLast => null;

	[JsonIgnore]
	public NetworkGuildBossDifficultyCallerUserState CallerUserState => null;

	[JsonConstructor]
	public NetworkGuildBossDifficulty()
	{
	}

	public NetworkGuildBossDifficulty(int difficulty, long userDamage)
	{
	}

	public void UpdateInfo(NetworkGuildBossDifficulty other)
	{
	}

	public void SetUserDamage(long damage)
	{
	}
}
