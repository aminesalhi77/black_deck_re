namespace BlackDeck;

public class NetworkGuildBossRevision
{
	[JsonProperty("Type")]
	private int type; //Field offset: 0x10
	[JsonProperty("Revision")]
	private int revision; //Field offset: 0x14

	public NetworkGuildBossRevision() { }

	public NetworkGuildBossRevision(int type, int revision) { }

}

