namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkGuildWarMetadataLeaderboard
{
	[JsonProperty("position")]
	private int position; //Field offset: 0x10
	[JsonProperty("league")]
	private int league; //Field offset: 0x14
	[JsonProperty("is_up")]
	private bool isUp; //Field offset: 0x18
	[JsonProperty("is_down")]
	private bool isDown; //Field offset: 0x19
	[JsonProperty("is_stay")]
	private bool isStay; //Field offset: 0x1A
	[JsonProperty("week")]
	private int week; //Field offset: 0x1C
	[JsonProperty("points")]
	private int points; //Field offset: 0x20

	[JsonIgnore]
	public bool IsDown
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public bool IsStay
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public bool IsUp
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public GuildWarLeague League
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int Points
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int Position
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int Week
	{
		 get { } //Length: 8
	}

	public NetworkGuildWarMetadataLeaderboard() { }

	public virtual bool Equals(object obj) { }

	public bool get_IsDown() { }

	public bool get_IsStay() { }

	public bool get_IsUp() { }

	public GuildWarLeague get_League() { }

	public int get_Points() { }

	public int get_Position() { }

	public int get_Week() { }

	public void UpdateGuildWardLeaderboard(NetworkGuildWarMetadataLeaderboard leaderboard) { }

}

