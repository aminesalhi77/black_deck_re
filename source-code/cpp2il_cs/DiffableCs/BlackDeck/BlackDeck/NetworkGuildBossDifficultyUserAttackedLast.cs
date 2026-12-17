namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkGuildBossDifficultyUserAttackedLast
{
	[JsonProperty("UserId")]
	private string userId; //Field offset: 0x10
	[JsonProperty("Time")]
	private long time; //Field offset: 0x18

	[JsonIgnore]
	public long Time
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string UserId
	{
		 get { } //Length: 8
	}

	public NetworkGuildBossDifficultyUserAttackedLast() { }

	public long get_Time() { }

	public string get_UserId() { }

}

