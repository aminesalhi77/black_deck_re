namespace BlackDeck;

public class NetworkParametersGuildWarChampionUpdatePosition : NetworkParametersBase
{
	[JsonProperty("position_0")]
	public int Position0; //Field offset: 0x88
	[JsonProperty("position_1")]
	public int Position1; //Field offset: 0x8C
	[JsonProperty("position_2")]
	public int Position2; //Field offset: 0x90
	[JsonProperty("position_god_0")]
	public int PositionGod0; //Field offset: 0x94

	public NetworkParametersGuildWarChampionUpdatePosition() { }

}

