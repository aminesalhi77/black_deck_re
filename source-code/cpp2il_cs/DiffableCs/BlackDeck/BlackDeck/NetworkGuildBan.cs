namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkGuildBan
{
	[JsonProperty("Reason")]
	private string reason; //Field offset: 0x10
	[JsonProperty("BanTime")]
	private long banTime; //Field offset: 0x18
	[JsonProperty("AutoUnbanTime")]
	private long autoUnbanTime; //Field offset: 0x20

	[JsonIgnore]
	public long AutoUnbanTime
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public long BanTime
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string Reason
	{
		 get { } //Length: 8
	}

	public NetworkGuildBan() { }

	public virtual bool Equals(object obj) { }

	public long get_AutoUnbanTime() { }

	public long get_BanTime() { }

	public string get_Reason() { }

}

