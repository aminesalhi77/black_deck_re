namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class BuildSummary : PlayFabBaseModel
{
	public string BuildId; //Field offset: 0x10
	public string BuildName; //Field offset: 0x18
	public Nullable<DateTime> CreationTime; //Field offset: 0x20
	public Dictionary<String, String> Metadata; //Field offset: 0x30
	public List<BuildRegion> RegionConfigurations; //Field offset: 0x38

	public BuildSummary() { }

}

