namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkParametersGuildCreateEdit : NetworkParametersBase
{
	[JsonProperty("Name")]
	public string Name; //Field offset: 0x88
	[JsonProperty("Description")]
	public string Description; //Field offset: 0x90
	[JsonProperty("LangTag")]
	public string LangTag; //Field offset: 0x98
	[JsonProperty("AvatarUrl")]
	public string AvatarUrl; //Field offset: 0xA0
	[JsonProperty("Open")]
	public bool Open; //Field offset: 0xA8
	[JsonProperty("MaxCount")]
	public int MaxCount; //Field offset: 0xAC
	[JsonProperty("MinRank")]
	public int MinRank; //Field offset: 0xB0
	[JsonProperty("Shard")]
	public int Shard; //Field offset: 0xB4

	public NetworkParametersGuildCreateEdit() { }

}

