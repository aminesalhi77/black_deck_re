namespace BlackDeck;

public class NetworkGuildBossDifficultyCallerUserState
{
	[JsonProperty("UserDamage")]
	private long userDamage; //Field offset: 0x10

	[JsonIgnore]
	public long UserDamage
	{
		 get { } //Length: 8
	}

	[JsonConstructor]
	public NetworkGuildBossDifficultyCallerUserState() { }

	public NetworkGuildBossDifficultyCallerUserState(long userDamage) { }

	public long get_UserDamage() { }

	public void SetUserDamage(long damage) { }

}

