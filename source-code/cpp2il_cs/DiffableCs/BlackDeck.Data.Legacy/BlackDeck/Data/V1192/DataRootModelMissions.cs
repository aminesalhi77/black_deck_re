namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataRootModelMissions
{
	[CompilerGenerated]
	private List<DataModelMission> <Missions>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Dictionary<MissionType, Int32> <Tiers>k__BackingField; //Field offset: 0x18

	[JsonProperty("Missions")]
	public List<DataModelMission> Missions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("Tiers")]
	public Dictionary<MissionType, Int32> Tiers
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConstructor]
	public DataRootModelMissions() { }

	[CompilerGenerated]
	public List<DataModelMission> get_Missions() { }

	[CompilerGenerated]
	public Dictionary<MissionType, Int32> get_Tiers() { }

	[CompilerGenerated]
	public void set_Missions(List<DataModelMission> value) { }

	[CompilerGenerated]
	public void set_Tiers(Dictionary<MissionType, Int32> value) { }

}

