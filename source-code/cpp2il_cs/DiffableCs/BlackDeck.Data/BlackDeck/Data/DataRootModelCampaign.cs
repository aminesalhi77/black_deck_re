namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelCampaign : DataRootModelBase, IDataModelCampaign
{
	[JsonProperty("Progress")]
	public List<DataModelProgressCampaign> Progress; //Field offset: 0x10
	[JsonProperty("LastCampaignEpisodeEntered")]
	public int LastCampaignEpisodeEntered; //Field offset: 0x18
	[JsonProperty("LastCampaignLevelEntered")]
	public int LastCampaignLevelEntered; //Field offset: 0x1C

	[JsonIgnore]
	private override int BlackDeck.IDataModelCampaign.LastCampaignEpisodeEntered
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelCampaign.LastCampaignLevelEntered
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override IReadOnlyList<IDataModelProgressCampaign> BlackDeck.IDataModelCampaign.Progress
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "LastCampaignEpisodeEntered")]
	public int LastCampaignEpisodeEnteredProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "LastCampaignLevelEntered")]
	public int LastCampaignLevelEnteredProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "Progress")]
	public List<DataModelProgressCampaign> ProgressProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataRootModelCampaign() { }

	private override int BlackDeck.IDataModelCampaign.get_LastCampaignEpisodeEntered() { }

	private override int BlackDeck.IDataModelCampaign.get_LastCampaignLevelEntered() { }

	private override IReadOnlyList<IDataModelProgressCampaign> BlackDeck.IDataModelCampaign.get_Progress() { }

	public int get_LastCampaignEpisodeEnteredProto() { }

	public int get_LastCampaignLevelEnteredProto() { }

	public List<DataModelProgressCampaign> get_ProgressProto() { }

	public void set_LastCampaignEpisodeEnteredProto(int value) { }

	public void set_LastCampaignLevelEnteredProto(int value) { }

	public void set_ProgressProto(List<DataModelProgressCampaign> value) { }

}

