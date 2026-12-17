namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkGuildWarInfo
{
	[JsonProperty("war_id")]
	private string warId; //Field offset: 0x10
	[JsonProperty("date_start")]
	private long dataStart; //Field offset: 0x18
	[JsonProperty("date_end")]
	private long dataEnd; //Field offset: 0x20
	[JsonProperty("guild_id_0")]
	private string guildId0; //Field offset: 0x28
	[JsonProperty("guild_id_1")]
	private string guildId1; //Field offset: 0x30
	[JsonProperty("guild_score_factor_1")]
	private float guildScoreFactor1; //Field offset: 0x38
	[JsonProperty("week")]
	private int week; //Field offset: 0x3C
	[JsonIgnore]
	private DateTime _startTime; //Field offset: 0x40
	[JsonIgnore]
	private DateTime _endTime; //Field offset: 0x48

	[JsonIgnore]
	public DateTime EndTime
	{
		 get { } //Length: 176
	}

	[JsonIgnore]
	public string GuildId0
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string GuildId1
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public float GuildScoreFactor1
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public DateTime StartTime
	{
		 get { } //Length: 176
	}

	[JsonIgnore]
	public string WarId
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int Week
	{
		 get { } //Length: 8
	}

	public NetworkGuildWarInfo() { }

	public virtual bool Equals(object obj) { }

	public DateTime get_EndTime() { }

	public string get_GuildId0() { }

	public string get_GuildId1() { }

	public float get_GuildScoreFactor1() { }

	public DateTime get_StartTime() { }

	public string get_WarId() { }

	public int get_Week() { }

	public void UpdateWarInfo(NetworkGuildWarInfo other) { }

	public void Validate() { }

}

