namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataRootModelLevels
{
	[JsonProperty("CampaignLevels")]
	public List<DataModelProgressCampaign> CampaignLevels; //Field offset: 0x10
	[JsonProperty("DungeonsMode")]
	public Dictionary<String, DataModelProgressDungeon> DungeonModeProgress; //Field offset: 0x18

	public DataRootModelLevels() { }

}

