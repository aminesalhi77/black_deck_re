namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class MatchmakeRequest : PlayFabRequestCommon
{
	public string BuildVersion; //Field offset: 0x18
	public string CharacterId; //Field offset: 0x20
	public Dictionary<String, String> CustomTags; //Field offset: 0x28
	public string GameMode; //Field offset: 0x30
	public string LobbyId; //Field offset: 0x38
	public Nullable<Region> Region; //Field offset: 0x40
	public Nullable<Boolean> StartNewIfNoneFound; //Field offset: 0x48
	public string StatisticName; //Field offset: 0x50
	public CollectionFilter TagFilter; //Field offset: 0x58

	public MatchmakeRequest() { }

}

