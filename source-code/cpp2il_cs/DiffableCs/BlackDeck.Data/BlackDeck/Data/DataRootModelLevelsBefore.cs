namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public class DataRootModelLevelsBefore : DataRootModelBase
{
	[JsonProperty("CampaignLevels")]
	public List<DataModelProgressCampaign> CampaignLevels; //Field offset: 0x10
	[JsonProperty("DungeonsMode")]
	public Dictionary<String, DataModelProgressDungeon> DungeonModeProgress; //Field offset: 0x18

	[JsonIgnore]
	[ProtoMember(1, Name = "CampaignLevels")]
	public List<DataModelProgressCampaign> CampaignLevelsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "DungeonModeProgress")]
	public Dictionary<String, DataModelProgressDungeon> DungeonModeProgressProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataRootModelLevelsBefore() { }

	public List<DataModelProgressCampaign> get_CampaignLevelsProto() { }

	public Dictionary<String, DataModelProgressDungeon> get_DungeonModeProgressProto() { }

	public void set_CampaignLevelsProto(List<DataModelProgressCampaign> value) { }

	public void set_DungeonModeProgressProto(Dictionary<String, DataModelProgressDungeon> value) { }

}

