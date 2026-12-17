using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkParametersGuildWarChampionUpdatePosition : NetworkParametersBase
{
	[JsonProperty("position_0")]
	public int Position0;

	[JsonProperty("position_1")]
	public int Position1;

	[JsonProperty("position_2")]
	public int Position2;

	[JsonProperty("position_god_0")]
	public int PositionGod0;
}
