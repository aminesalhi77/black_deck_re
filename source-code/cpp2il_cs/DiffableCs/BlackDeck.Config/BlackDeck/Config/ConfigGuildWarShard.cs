namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ConfigGuildWarShard
{
	[JsonProperty("shard")]
	[SerializeField]
	internal string shard; //Field offset: 0x10
	[JsonProperty("version")]
	[SerializeField]
	internal string version; //Field offset: 0x18
	[JsonProperty("isDisable")]
	[SerializeField]
	internal bool isDisable; //Field offset: 0x20
	[JsonProperty("configGuildWar")]
	[SerializeField]
	internal ConfigGuildWar configGuildWar; //Field offset: 0x28

	public ConfigGuildWarShard() { }

}

