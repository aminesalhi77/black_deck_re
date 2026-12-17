namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkGuildBossDifficulty
{
	[JsonProperty("Difficulty")]
	private int difficulty; //Field offset: 0x10
	[JsonProperty("ReceivedDamage")]
	private long receivedDamage; //Field offset: 0x18
	[JsonProperty("UserAttackedCount")]
	private int userAttackedCount; //Field offset: 0x20
	[JsonProperty("UserAttackedLast")]
	private NetworkGuildBossDifficultyUserAttackedLast userAttackedLast; //Field offset: 0x28
	[JsonProperty("CallerUserState")]
	private NetworkGuildBossDifficultyCallerUserState callerUserState; //Field offset: 0x30

	[JsonIgnore]
	public NetworkGuildBossDifficultyCallerUserState CallerUserState
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public GuildBossDifficulty Difficulty
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public long ReceivedDamage
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int UserAttackedCount
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public NetworkGuildBossDifficultyUserAttackedLast UserAttackedLast
	{
		 get { } //Length: 8
	}

	[JsonConstructor]
	public NetworkGuildBossDifficulty() { }

	public NetworkGuildBossDifficulty(int difficulty, long userDamage) { }

	public NetworkGuildBossDifficultyCallerUserState get_CallerUserState() { }

	public GuildBossDifficulty get_Difficulty() { }

	public long get_ReceivedDamage() { }

	public int get_UserAttackedCount() { }

	public NetworkGuildBossDifficultyUserAttackedLast get_UserAttackedLast() { }

	public void SetUserDamage(long damage) { }

	public void UpdateInfo(NetworkGuildBossDifficulty other) { }

}

