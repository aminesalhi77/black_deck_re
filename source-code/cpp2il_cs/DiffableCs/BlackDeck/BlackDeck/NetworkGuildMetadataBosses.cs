namespace BlackDeck;

public class NetworkGuildMetadataBosses
{
	[JsonProperty("TimeShift")]
	private int timeShift; //Field offset: 0x10

	[JsonIgnore]
	public int TimeShift
	{
		 get { } //Length: 8
	}

	public NetworkGuildMetadataBosses() { }

	[NullableContext(1)]
	public virtual bool Equals(object obj) { }

	public int get_TimeShift() { }

}

