using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkParametersGuildCreateEdit : NetworkParametersBase
{
	[JsonProperty("Name")]
	public string Name;

	[JsonProperty("Description")]
	public string Description;

	[JsonProperty("LangTag")]
	public string LangTag;

	[JsonProperty("AvatarUrl")]
	public string AvatarUrl;

	[JsonProperty("Open")]
	public bool Open;

	[JsonProperty("MaxCount")]
	public int MaxCount;

	[JsonProperty("MinRank")]
	public int MinRank;

	[JsonProperty("Shard")]
	public int Shard;
}
