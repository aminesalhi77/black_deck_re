namespace BlackDeck;

public class NetworkGuildLevel
{
	[JsonProperty("CurrentExp")]
	private int currentExp; //Field offset: 0x10
	[JsonProperty("MaxExp")]
	private int maxExp; //Field offset: 0x14

	[JsonIgnore]
	public int CurrentTotalExp
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int MaxExp
	{
		 get { } //Length: 8
	}

	public NetworkGuildLevel() { }

	[NullableContext(1)]
	public virtual bool Equals(object obj) { }

	public int get_CurrentTotalExp() { }

	public int get_MaxExp() { }

}

