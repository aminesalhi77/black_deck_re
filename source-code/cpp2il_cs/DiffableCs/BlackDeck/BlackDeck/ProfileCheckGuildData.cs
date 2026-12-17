namespace BlackDeck;

public class ProfileCheckGuildData
{
	[JsonProperty("JoinRequestCount")]
	private int joinRequestCount; //Field offset: 0x10
	[JsonProperty("BansCount")]
	private int bansCount; //Field offset: 0x14

	[JsonIgnore]
	public int BansCount
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int JoinRequestCount
	{
		 get { } //Length: 8
	}

	[JsonConstructor]
	public ProfileCheckGuildData() { }

	public int get_BansCount() { }

	public int get_JoinRequestCount() { }

}

