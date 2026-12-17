namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class CurrentGamesRequest : PlayFabRequestCommon
{
	public string BuildVersion; //Field offset: 0x18
	public string GameMode; //Field offset: 0x20
	public Nullable<Region> Region; //Field offset: 0x28
	public string StatisticName; //Field offset: 0x30
	public CollectionFilter TagFilter; //Field offset: 0x38

	public CurrentGamesRequest() { }

}

